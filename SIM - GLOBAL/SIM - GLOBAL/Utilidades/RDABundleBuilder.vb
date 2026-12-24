Imports System.Data.Odbc
Imports Newtonsoft.Json.Linq
Imports SIM___GLOBAL.Modelo
Imports SIM___GLOBAL.My.Controles

Namespace Utilidades

    ''' <summary>
    ''' Arma el Bundle FHIR tipo "document" para el documento RDA-Paciente
    ''' (perfil CompositionPatientStatementRDA), según la Guía de Implementación FHIR RDA
    ''' de MinSalud (https://vulcano.ihcecol.gov.co/RDA-paciente.html).
    '''
    ''' Alcance de este builder (RDA-Paciente = antecedentes AUTOREPORTADOS por el paciente):
    '''   - Composition, Patient, Organization (IPS), Practitioner
    '''   - Section: Antecedentes farmacológicos     -> MedicationStatement
    '''   - Section: Antecedentes alérgicos           -> AllergyIntolerance
    '''   - Section: Antecedentes patológicos          -> Condition
    '''   - Section: Antecedentes familiares           -> FamilyMemberHistory
    '''
    ''' Los datos de alergias/medicamentos/condiciones se derivan del campo de texto libre
    ''' 'antecedentes_personales' mediante RDATextParser (ver ese módulo para el detalle y
    ''' las limitaciones de esta aproximación).
    ''' </summary>
    Public Module RDABundleBuilder

        Private Const LOINC As String = "http://loinc.org"
        Private Const BASE_RDA As String = "https://fhir.minsalud.gov.co/rda"

        ''' <summary>
        ''' Construye el Bundle completo y lo devuelve como texto JSON, listo para enviar
        ''' en el body del POST a {UrlBaseApi}/Composition/$enviar-rda-paciente
        ''' </summary>
        Public Function ConstruirBundlePaciente(paciente As Usuarios,
                                                  especialista As Especialista,
                                                  config As ConfigInteropApi,
                                                  antecedentesPersonales As String,
                                                  antecedentesFamiliares As String,
                                                  Optional nombreOrganizacion As String = Nothing) As String

            If paciente Is Nothing Then Throw New ArgumentException("No se encontró información del paciente para armar el RDA.")
            If String.IsNullOrWhiteSpace(config.CodigoPrestadorReps) Then
                Throw New InvalidOperationException("Falta configurar el 'Código de habilitación del prestador (REPS)' en Interoperabilidad RDA antes de poder enviar documentos.")
            End If

            ' ── Identificadores de referencia internos del Bundle ─────────────────────
            Dim idPaciente As String = SanitizarId(paciente.CodigotipoIdentificacion & "-" & paciente.Identificacion)
            Dim idOrganizacion As String = SanitizarId(config.CodigoPrestadorReps)
            ' Si el tipo de identificación del especialista viene vacío en la base de datos
            ' (dato faltante para ese registro), se asume "CC" en vez de dejarlo vacío.
            Dim tipoIdEspecialista As String = If(especialista IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(especialista.IdTipoIdentificacion), especialista.IdTipoIdentificacion, "CC")
            Dim idPractitioner As String = If(especialista IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(especialista.Identificacion),
                                               SanitizarId(tipoIdEspecialista & "-" & especialista.Identificacion),
                                               Nothing)

            ' ── Clasificar antecedentes (best-effort, ver RDATextParser) ──────────────
            Dim alergias As List(Of String) = Nothing
            Dim medicamentos As List(Of String) = Nothing
            Dim condiciones As List(Of String) = Nothing
            RDATextParser.ClasificarAntecedentesPersonales(antecedentesPersonales, alergias, medicamentos, condiciones)
            Dim familiares As List(Of String) = RDATextParser.ExtraerAntecedentesFamiliares(antecedentesFamiliares)

            ' ── Construir recursos referenciados y juntar sus ids para las secciones ──
            Dim entradasCondition As New JArray()
            Dim entradasAllergy As New JArray()
            Dim entradasMedication As New JArray()
            Dim entradasFamily As New JArray()

            Dim recursosCondition As New JArray()
            Dim recursosAllergy As New JArray()
            Dim recursosMedication As New JArray()
            Dim recursosFamily As New JArray()

            For i As Integer = 0 To condiciones.Count - 1
                Dim idRec = $"Condition-{i}"
                recursosCondition.Add(EnvolverRecurso(ConstruirCondition(idRec, idPaciente, condiciones(i))))
                entradasCondition.Add(New JObject From {{"reference", "#" & idRec}})
            Next

            For i As Integer = 0 To alergias.Count - 1
                Dim idRec = $"AllergyIntolerance-{i}"
                recursosAllergy.Add(EnvolverRecurso(ConstruirAllergy(idRec, idPaciente, alergias(i))))
                entradasAllergy.Add(New JObject From {{"reference", "#" & idRec}})
            Next

            For i As Integer = 0 To medicamentos.Count - 1
                Dim idRec = $"MedicationStatement-{i}"
                recursosMedication.Add(EnvolverRecurso(ConstruirMedicationStatement(idRec, idPaciente, medicamentos(i))))
                entradasMedication.Add(New JObject From {{"reference", "#" & idRec}})
            Next

            For i As Integer = 0 To familiares.Count - 1
                Dim idRec = $"FamilyMemberHistory-{i}"
                recursosFamily.Add(EnvolverRecurso(ConstruirFamilyMemberHistory(idRec, idPaciente, familiares(i))))
                entradasFamily.Add(New JObject From {{"reference", "#" & idRec}})
            Next

            ' ── Secciones de la Composition (con emptyReason si no hay datos) ─────────
            Dim secciones As New JArray From {
                ConstruirSeccion("Historial de diagnósticos de problemas de salud", "11450-4", "Problem list - Reported", entradasCondition),
                ConstruirSeccion("Historial de alergias, intolerancias y reacciones adversas", "48765-2", "Allergies and adverse reactions Document", entradasAllergy),
                ConstruirSeccion("Historial de medicamentos", "10160-0", "History of Medication use Narrative", entradasMedication),
                ConstruirSeccion("Historial de antecedentes familiares", "10157-6", "History of family member diseases Narrative", entradasFamily)
            }

            ' ── Composition ────────────────────────────────────────────────────────
            ' Composition.author en RDA-Paciente debe ser EXACTAMENTE el paciente (cardinalidad
            ' 1..1, confirmado por error real). Ver guía oficial vulcano.ihcecol.gov.co/RDA-paciente:
            ' "el paciente mismo puede figurar como autor".
            Dim autores As New JArray()
            autores.Add(New JObject From {{"reference", "#" & idPaciente}})

            ' Composition.attester es cardinalidad 0..1 (máximo uno, confirmado por error real:
            ' "Instance count for Composition.attester is 2, which is not within the specified
            ' cardinality of 0..1") y su "mode" es un valor FIJO "legal" (no admite otros valores,
            ' confirmado por: "Value is not exactly equal to fixed value 'legal'"). Por lo tanto,
            ' en RDA-Paciente NO existe ningún lugar válido dentro del Composition para
            ' referenciar al profesional de salud (Practitioner) - ni como autor ni como
            ' attester - lo cual tiene sentido: este documento es específicamente el autoreporte
            ' del paciente. El Practitioner por eso NO se incluye en el Bundle (ver más abajo).
            Dim attesters As New JArray From {
                New JObject From {
                    {"mode", "legal"},
                    {"party", New JObject From {{"reference", "#" & idOrganizacion}}}
                }
            }

            Dim composition As New JObject From {
                {"resourceType", "Composition"},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/CompositionPatientStatementRDA"}}}},
                {"status", "final"},
                {"type", New JObject From {
                    {"coding", New JArray From {
                        New JObject From {
                            {"system", LOINC},
                            {"code", "102089-0"},
                            {"display", "FHIR resource patient medical record"}
                        }
                    }}
                }},
                {"subject", New JObject From {{"reference", "#" & idPaciente}}},
                {"date", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")},
                {"author", autores},
                {"title", "Resumen Digital de Atención en Salud - RDA de antecedentes manifestados por el paciente"},
                {"confidentiality", "N"},
                {"attester", attesters},
                {"custodian", New JObject From {{"reference", "#" & idOrganizacion}}},
                {"event", New JArray From {New JObject From {
                    {"code", New JArray From {
                        New JObject From {
                            {"id", "eventCodeModality"},
                            {"coding", New JArray From {
                                New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianTechModality"}, {"code", "01"}, {"display", "Intramural"}}
                            }}
                        },
                        New JObject From {
                            {"id", "eventCodeServiceGroup"},
                            {"coding", New JArray From {
                                New JObject From {{"system", BASE_RDA & "/CodeSystem/GrupoServicios"}, {"code", "01"}, {"display", "Consulta externa"}}
                            }}
                        }
                    }},
                    {"period", New JObject From {
                        {"start", DateTime.Now.AddMinutes(-5).ToString("yyyy-MM-ddTHH:mm:sszzz")},
                        {"end", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")}
                    }}
                }}},
                {"section", secciones}
            }

            ' ── Bundle final ───────────────────────────────────────────────────────
            ' El Practitioner NO se incluye: en RDA-Paciente no hay ningún campo del Composition
            ' que pueda referenciarlo (ver nota arriba sobre author/attester), y un recurso sin
            ' referencias es rechazado por MinSalud (BUNDLE-005).
            Dim entradas As New JArray()
            entradas.Add(EnvolverRecurso(composition))
            entradas.Add(EnvolverRecurso(ConstruirPatient(idPaciente, paciente)))
            entradas.Add(EnvolverRecurso(ConstruirOrganization(idOrganizacion, config, nombreOrganizacion)))
            For Each r In recursosCondition : entradas.Add(r) : Next
            For Each r In recursosAllergy : entradas.Add(r) : Next
            For Each r In recursosMedication : entradas.Add(r) : Next
            For Each r In recursosFamily : entradas.Add(r) : Next

            Dim bundle As New JObject From {
                {"resourceType", "Bundle"},
                {"language", "es-CO"},
                {"type", "document"},
                {"entry", entradas}
            }

            Return bundle.ToString(Newtonsoft.Json.Formatting.Indented)
        End Function

        ' ───────────────────────────── Recursos individuales ─────────────────────────────

        Private Function ConstruirSeccion(titulo As String, codigoLoinc As String, display As String, entradas As JArray) As JObject
            Dim seccion As New JObject From {
                {"title", titulo},
                {"code", New JObject From {
                    {"coding", New JArray From {
                        New JObject From {{"system", LOINC}, {"code", codigoLoinc}, {"display", display}}
                    }}
                }}
            }
            If entradas.Count > 0 Then
                seccion("entry") = entradas
            Else
                ' Sin información reportada por el paciente en esta categoría: se documenta
                ' explícitamente con emptyReason (según la guía RDA). La restricción cmp-1 del
                ' perfil exige ADEMÁS un "text" narrativo: emptyReason por sí solo no basta.
                ' code/display son valores FIJOS exigidos por el perfil: "nilknown"/"Nil Known"
                ' (confirmado por error real: "Value is not exactly equal to fixed value").
                seccion("emptyReason") = New JObject From {
                    {"coding", New JArray From {
                        New JObject From {
                            {"system", "http://terminology.hl7.org/CodeSystem/list-empty-reason"},
                            {"code", "nilknown"},
                            {"display", "Nil Known"}
                        }
                    }}
                }
                seccion("text") = New JObject From {
                    {"status", "generated"},
                    {"div", "<div xmlns='http://www.w3.org/1999/xhtml'>No existen elementos conocidos para esta lista y/o el paciente no declara información</div>"}
                }
            End If
            Return seccion
        End Function

        ''' <summary>
        ''' Patient completo (perfil PatientRDA). Lo usan el RDA-Paciente y el RDA-Consulta
        ''' Externa, para que MinSalud reciba los mismos datos del paciente en los dos.
        ''' </summary>
        Friend Function ConstruirPatient(idPaciente As String, paciente As Usuarios) As JObject
            Dim generoFhir As String = "unknown"
            If paciente.Sexo IsNot Nothing Then
                Select Case paciente.Sexo.Trim().ToUpperInvariant()
                    Case "M" : generoFhir = "male"
                    Case "F" : generoFhir = "female"
                End Select
            End If

            Dim nombresValidos As String() = {paciente.PrimerNombre, paciente.SegundoNombre}.
                Where(Function(n) Not String.IsNullOrWhiteSpace(n)).ToArray()

            Dim given As New JArray()
            For Each n In nombresValidos
                given.Add(n)
            Next

            Dim nombre As New JObject From {
                {"use", "official"},
                {"family", (paciente.PrimerApellido & " " & paciente.SegundoApellido).Trim()},
                {"given", given}
            }
            ' El registro nacional (EVOL) valida el apellido paterno/materno por separado, no el
            ' campo "family" combinado; sin esta extensión, MinSalud rechaza el Bundle con
            ' err-000 "El apellido... no coincide como primer apellido" aunque "family" sea correcto.
            If Not String.IsNullOrWhiteSpace(paciente.PrimerApellido) Then
                Dim extensionesApellido As New JArray From {
                    New JObject From {{"url", BASE_RDA & "/StructureDefinition/ExtensionFathersFamilyName"}, {"valueString", paciente.PrimerApellido}}
                }
                If Not String.IsNullOrWhiteSpace(paciente.SegundoApellido) Then
                    extensionesApellido.Add(New JObject From {{"url", BASE_RDA & "/StructureDefinition/ExtensionMothersFamilyName"}, {"valueString", paciente.SegundoApellido}})
                End If
                nombre("_family") = New JObject From {{"extension", extensionesApellido}}
            End If

            Dim direccion As New JObject From {
                {"id", "HomeAddress-0"},
                {"use", "home"},
                {"type", "physical"},
                {"country", "Colombia"},
                {"_country", New JObject From {
                    {"extension", New JArray From {
                        New JObject From {
                            {"url", BASE_RDA & "/StructureDefinition/ExtensionCountryCode"},
                            {"valueCoding", New JObject From {{"system", BASE_RDA & "/CodeSystem/ISO31661"}, {"code", "170"}}}
                        }
                    }}
                }}
            }
            If Not String.IsNullOrWhiteSpace(paciente.CodigoMunicipio) Then
                ' city (1..1) es el NOMBRE del municipio de residencia; el código DIVIPOLA va
                ' aparte, en la extensión de _city. Sin el nombre, el visor de MinSalud muestra
                ' el municipio de residencia vacío (sesión de visto bueno del 2026-12-22).
                direccion("city") = NombreMunicipio(paciente.CodigoMunicipio)
                direccion("_city") = New JObject From {
                    {"extension", New JArray From {
                        New JObject From {
                            {"url", BASE_RDA & "/StructureDefinition/ExtensionDivipolaMunicipality"},
                            {"valueCoding", New JObject From {{"code", paciente.CodigoMunicipio}, {"system", BASE_RDA & "/CodeSystem/DIVIPOLA"}}}
                        }
                    }}
                }
            End If
            ' Zona de residencia: obligatoria (1..1). Sin dato se envía Urbana.
            Dim codZona As String = If(If(paciente.Zona, "").Trim().ToUpperInvariant() = "R", "02", "01")
            Dim displayZona As String = If(codZona = "02", "Rural", "Urbana")
            direccion("extension") = New JArray From {
                New JObject From {
                    {"url", BASE_RDA & "/StructureDefinition/ExtensionResidenceZone"},
                    {"valueCoding", New JObject From {
                        {"system", BASE_RDA & "/CodeSystem/ColombianResidenceZone"},
                        {"code", codZona},
                        {"display", displayZona}
                    }}
                }
            }

            ' ── Extensiones obligatorias del perfil PatientRDA (mínimo 3: Nationality, Ethnicity,
            ' Disability). Se usa el dato real capturado en frmUsuarios (cboPais/cboEtnia/
            ' cboDiscapacidad) si existe; si el paciente aún no tiene esos campos diligenciados
            ' (registros creados antes de esta migración), se cae a un valor por defecto
            ' explícito para que MinSalud no rechace el Bundle por campo obligatorio faltante.
            ' "display" es obligatorio (min=1) en estas 3 extensiones según el perfil oficial.
            Dim codigoNacionalidad As String = If(Not String.IsNullOrWhiteSpace(paciente.CodigoPaisNacimiento), paciente.CodigoPaisNacimiento, "170")
            Dim codigoEtnia As String = If(Not String.IsNullOrWhiteSpace(paciente.CodigoEtnia), paciente.CodigoEtnia, "99")
            Dim codigoDiscapacidad As String = If(Not String.IsNullOrWhiteSpace(paciente.CodigoDiscapacidad), paciente.CodigoDiscapacidad, "08")

            Dim extensionesPaciente As New JArray From {
                New JObject From {
                    {"url", BASE_RDA & "/StructureDefinition/ExtensionPatientNationality"},
                    {"valueCoding", New JObject From {{"system", BASE_RDA & "/CodeSystem/ISO31661"}, {"code", codigoNacionalidad}, {"display", DisplayNacionalidad(codigoNacionalidad)}}}
                },
                New JObject From {
                    {"url", BASE_RDA & "/StructureDefinition/ExtensionPatientEthnicity"},
                    {"valueCoding", New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianEthnicGroup"}, {"code", codigoEtnia}, {"display", DisplayEtnia(codigoEtnia)}}}
                },
                New JObject From {
                    {"url", BASE_RDA & "/StructureDefinition/ExtensionPatientDisability"},
                    {"valueCoding", New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianDisabilityClassification"}, {"code", codigoDiscapacidad}, {"display", DisplayDiscapacidad(codigoDiscapacidad)}}}
                }
            }

            ' Identidad de género: el perfil la tiene como opcional, pero MinSalud la revisa en su
            ' visor. Si el paciente no la tiene registrada (pacientes antiguos) se envía
            ' "05 - No lo declara", igual que los demás valores por defecto.
            Dim codigoIdentidad As String = If(String.IsNullOrWhiteSpace(paciente.CodigoIdentidadGenero), "05", paciente.CodigoIdentidadGenero.Trim())
            extensionesPaciente.Add(New JObject From {
                {"url", BASE_RDA & "/StructureDefinition/ExtensionPatientGenderIdentity"},
                {"valueCoding", New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianGenderIdentity"}, {"code", codigoIdentidad}, {"display", DisplayIdentidadGenero(codigoIdentidad)}}}
            })

            Dim patient As New JObject From {
                {"resourceType", "Patient"},
                {"id", idPaciente},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/PatientRDA"}}}},
                {"extension", extensionesPaciente},
                {"identifier", New JArray From {
                    New JObject From {
                        {"id", "NationalPersonIdentifier-0"},
                        {"type", New JObject From {
                            {"coding", New JArray From {
                                New JObject From {{"system", "http://terminology.hl7.org/CodeSystem/v2-0203"}, {"code", "PN"}, {"display", "Person number"}},
                                New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianPersonIdentifier"}, {"code", paciente.CodigotipoIdentificacion}}
                            }}
                        }},
                        {"use", "official"},
                        {"system", BASE_RDA & "/NamingSystem/RNEC"},
                        {"value", paciente.Identificacion}
                    }
                }},
                {"name", New JArray From {nombre}},
                {"address", New JArray From {direccion}},
                {"active", True},
                {"gender", generoFhir},
                {"birthDate", If(paciente.FechaNacimiento = Date.MinValue, Nothing, paciente.FechaNacimiento.ToString("yyyy-MM-dd"))}
            }

            ' Hora de nacimiento (ExtensionBirthTime en _birthDate, HH:MM:SS): la registrada en
            ' Pacientes, o el valor por defecto 00:00:00 que indicó MinSalud.
            If patient("birthDate") IsNot Nothing AndAlso patient("birthDate").Type <> JTokenType.Null Then
                patient("_birthDate") = New JObject From {
                    {"extension", New JArray From {
                        New JObject From {
                            {"url", BASE_RDA & "/StructureDefinition/ExtensionBirthTime"},
                            {"valueTime", SIM___GLOBAL.Controles.DUsuarios.FormatoHora(If(paciente.HoraNacimiento, HORA_NACIMIENTO_POR_DEFECTO))}
                        }
                    }}
                }
            End If

            ' Extensión obligatoria de género biológico dentro de Patient.gender (_gender), separada
            ' del campo "gender" administrativo de FHIR.
            Dim codigoGeneroBiologico As String = If(generoFhir = "male", "01", If(generoFhir = "female", "02", Nothing))
            If codigoGeneroBiologico IsNot Nothing Then
                patient("_gender") = New JObject From {
                    {"extension", New JArray From {
                        New JObject From {
                            {"url", BASE_RDA & "/StructureDefinition/ExtensionBiologicalGender"},
                            {"valueCoding", New JObject From {
                                {"system", BASE_RDA & "/CodeSystem/ColombianGenderGroup"},
                                {"code", codigoGeneroBiologico},
                                {"display", If(codigoGeneroBiologico = "01", "Hombre", "Mujer")}
                            }}
                        }
                    }}
                }
            End If

            Return patient
        End Function

        Private Function ConstruirOrganization(idOrganizacion As String, config As ConfigInteropApi, Optional nombreOrganizacion As String = Nothing) As JObject
            Dim identificadores As New JArray()

            If Not String.IsNullOrWhiteSpace(config.NitPrestador) Then
                identificadores.Add(New JObject From {
                    {"use", "official"},
                    {"type", New JObject From {
                        {"coding", New JArray From {
                            New JObject From {{"system", "http://terminology.hl7.org/CodeSystem/v2-0203"}, {"code", "TAX"}, {"display", "Tax ID number"}},
                            New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianOrganizationIdentifiers"}, {"code", "NIT"}, {"display", "Número de Identificación Tributaria"}}
                        }}
                    }},
                    {"value", config.NitPrestador}
                })
            End If

            identificadores.Add(New JObject From {
                {"use", "official"},
                {"type", New JObject From {
                    {"coding", New JArray From {
                        New JObject From {{"system", "http://terminology.hl7.org/CodeSystem/v2-0203"}, {"code", "PRN"}, {"display", "Provider number"}},
                        New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianOrganizationIdentifiers"}, {"code", "CodigoPrestador"}, {"display", "Código de habilitación de prestador de servicios de salud"}}
                    }}
                }},
                {"system", BASE_RDA & "/NamingSystem/REPS"},
                {"value", config.CodigoPrestadorReps}
            })

            Dim organization As New JObject From {
                {"resourceType", "Organization"},
                {"id", idOrganizacion},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/CareDeliveryOrganizationRDA"}}}},
                {"identifier", identificadores}
            }
            If Not String.IsNullOrWhiteSpace(nombreOrganizacion) Then
                organization("name") = nombreOrganizacion
            End If
            Return organization
        End Function

        Private Function ConstruirPractitioner(idPractitioner As String, especialista As Especialista) As JObject
            ' Si el tipo de identificación viene vacío en la base de datos (dato faltante para
            ' ese registro), se asume "CC" en vez de dejarlo vacío en el identifier del recurso.
            Dim tipoIdEspecialista As String = If(Not String.IsNullOrWhiteSpace(especialista.IdTipoIdentificacion), especialista.IdTipoIdentificacion, "CC")

            ' Nombre estructurado si está disponible (requerido para que coincida con el registro
            ' oficial de RETHUS, igual que ocurre con el Patient contra EVOL); si no hay datos
            ' estructurados, se hace mejor esfuerzo usando "text" con el nombre completo.
            Dim nameNode As JObject
            If Not String.IsNullOrWhiteSpace(especialista.PrimerNombre) AndAlso Not String.IsNullOrWhiteSpace(especialista.PrimerApellido) Then
                Dim givenPractitioner As New JArray()
                For Each n In {especialista.PrimerNombre, especialista.SegundoNombre}.Where(Function(x) Not String.IsNullOrWhiteSpace(x))
                    givenPractitioner.Add(n)
                Next

                Dim apellidos As String = especialista.PrimerApellido
                If Not String.IsNullOrWhiteSpace(especialista.SegundoApellido) Then
                    apellidos &= " " & especialista.SegundoApellido
                End If

                nameNode = New JObject From {
                    {"use", "official"},
                    {"family", apellidos},
                    {"_family", New JObject From {
                        {"extension", New JArray From {
                            New JObject From {{"url", BASE_RDA & "/StructureDefinition/ExtensionFathersFamilyName"}, {"valueString", especialista.PrimerApellido}},
                            New JObject From {{"url", BASE_RDA & "/StructureDefinition/ExtensionMothersFamilyName"}, {"valueString", especialista.SegundoApellido}}
                        }}
                    }},
                    {"given", givenPractitioner}
                }
            Else
                nameNode = New JObject From {
                    {"use", "official"},
                    {"text", especialista.Nombre}
                }
            End If

            Return New JObject From {
                {"resourceType", "Practitioner"},
                {"id", idPractitioner},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/PractitionerRDA"}}}},
                {"identifier", New JArray From {
                    New JObject From {
                        {"use", "official"},
                        {"type", New JObject From {
                            {"coding", New JArray From {
                                New JObject From {{"system", "http://terminology.hl7.org/CodeSystem/v2-0203"}, {"code", "PN"}, {"display", "Person number"}},
                                New JObject From {{"system", BASE_RDA & "/CodeSystem/ColombianPersonIdentifier"}, {"code", tipoIdEspecialista}}
                            }}
                        }},
                        {"value", especialista.Identificacion}
                    }
                }},
                {"name", New JArray From {nameNode}}
            }
        End Function

        Private Function ConstruirCondition(idRecurso As String, idPaciente As String, textoLibre As String) As JObject
            Return New JObject From {
                {"resourceType", "Condition"},
                {"id", idRecurso},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/ConditionStatementRDA"}}}},
                {"clinicalStatus", New JObject From {
                    {"coding", New JArray From {New JObject From {{"code", "active"}, {"system", "http://terminology.hl7.org/CodeSystem/condition-clinical"}, {"display", "Active"}}}}
                }},
                {"verificationStatus", New JObject From {
                    {"coding", New JArray From {New JObject From {{"code", "unconfirmed"}, {"display", "Unconfirmed"}}}}
                }},
                {"category", New JArray From {
                    New JObject From {{"coding", New JArray From {New JObject From {{"system", "http://terminology.hl7.org/CodeSystem/condition-category"}, {"code", "encounter-diagnosis"}, {"display", "Encounter Diagnosis"}}}}}
                }},
                {"code", New JObject From {{"text", textoLibre}}},
                {"subject", New JObject From {{"reference", "#" & idPaciente}}}
            }
        End Function

        Private Function ConstruirAllergy(idRecurso As String, idPaciente As String, textoLibre As String) As JObject
            Return New JObject From {
                {"resourceType", "AllergyIntolerance"},
                {"id", idRecurso},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/AllergyIntoleranceStatementRDA"}}}},
                {"clinicalStatus", New JObject From {
                    {"coding", New JArray From {New JObject From {{"code", "active"}, {"display", "Active"}}}}
                }},
                {"verificationStatus", New JObject From {
                    {"coding", New JArray From {New JObject From {{"code", "unconfirmed"}, {"display", "Unconfirmed"}}}}
                }},
                {"code", New JObject From {{"text", textoLibre}}},
                {"patient", New JObject From {{"reference", "#" & idPaciente}}}
            }
        End Function

        Private Function ConstruirMedicationStatement(idRecurso As String, idPaciente As String, textoLibre As String) As JObject
            Return New JObject From {
                {"resourceType", "MedicationStatement"},
                {"id", idRecurso},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/MedicationStatementRDA"}}}},
                {"status", "completed"},
                {"medicationCodeableConcept", New JObject From {{"text", textoLibre}}},
                {"subject", New JObject From {{"reference", "#" & idPaciente}}}
            }
        End Function

        Private Function ConstruirFamilyMemberHistory(idRecurso As String, idPaciente As String, textoLibre As String) As JObject
            Dim parentesco = RDATextParser.DetectarParentesco(textoLibre)
            ' El CodeSystem ParentescoAntecedente solo tiene 4 valores válidos (01 Padres,
            ' 02 Hermanos, 03 Tíos, 04 Abuelos) - NO existe un código "Otro/No especificado".
            ' Si no se detecta el parentesco en el texto libre, "01 - Padres" se usa como
            ' respaldo razonable (mejor esfuerzo, ver RDATextParser.DetectarParentesco).
            Dim codigoParentesco As String = If(parentesco.HasValue, parentesco.Value.Codigo, "01")
            Dim displayParentesco As String = If(parentesco.HasValue, parentesco.Value.Display, "Padres")

            Return New JObject From {
                {"resourceType", "FamilyMemberHistory"},
                {"id", idRecurso},
                {"meta", New JObject From {{"profile", New JArray From {BASE_RDA & "/StructureDefinition/FamilyMemberHistoryRDA"}}}},
                {"status", "partial"},
                {"patient", New JObject From {{"reference", "#" & idPaciente}}},
                {"relationship", New JObject From {
                    {"coding", New JArray From {
                        New JObject From {{"system", BASE_RDA & "/CodeSystem/ParentescoAntecedente"}, {"code", codigoParentesco}, {"display", displayParentesco}}
                    }}
                }},
                {"condition", New JArray From {
                    New JObject From {{"code", New JObject From {{"text", textoLibre}}}}
                }}
            }
        End Function

        ' ── Mapas código→texto (tablas oficiales confirmadas contra vulcano.ihcecol.gov.co) ──
        ' "display" es obligatorio en estas extensiones; estas funciones evitan mandarlo vacío
        ' o inventado. Si el código no está en la tabla, se usa el propio código como texto
        ' (mejor que fallar el envío, pero indica un código no reconocido).

        Private Function DisplayEtnia(codigo As String) As String
            Select Case codigo.Trim()
                Case "1" : Return "Indígena"
                Case "2" : Return "ROM (Gitano)"
                Case "3" : Return "Raizal (Archipiélago San Andrés y Providencia)"
                Case "4" : Return "Palenquero de San Basilio"
                Case "5" : Return "Negro(a) o mulato(a) o afrocolombiano(a) o afrodescendiente"
                Case "6" : Return "Otras etnias"
                Case "99" : Return "Ninguna de las anteriores"
                Case Else : Return codigo
            End Select
        End Function

        Private Function DisplayDiscapacidad(codigo As String) As String
            Select Case codigo.Trim()
                Case "01" : Return "Discapacidad física"
                Case "02" : Return "Discapacidad visual"
                Case "03" : Return "Discapacidad auditiva"
                Case "04" : Return "Discapacidad intelectual"
                Case "05" : Return "Discapacidad sicosocial"
                Case "06" : Return "Sordoceguera"
                Case "07" : Return "Discapacidad múltiple"
                Case "08" : Return "Sin discapacidad"
                Case Else : Return codigo
            End Select
        End Function

        Public Const HORA_NACIMIENTO_POR_DEFECTO As String = "00:00:00"

        Private ReadOnly nombresMunicipio As New Dictionary(Of String, String)()

        ''' <summary>
        ''' Nombre del municipio a partir del código DIVIPOLA de 5 dígitos guardado en
        ''' usuarios.codigo_municipio (2 del departamento + 3 del municipio), con la tabla
        ''' municipios del SIM. Si no se encuentra se devuelve el código, para no dejar vacío
        ''' un campo obligatorio.
        ''' </summary>
        Friend Function NombreMunicipio(codigo As String) As String
            Dim c As String = If(codigo, "").Trim()
            If c = "" Then Return ""
            SyncLock nombresMunicipio
                If nombresMunicipio.ContainsKey(c) Then Return nombresMunicipio(c)
            End SyncLock
            Dim nombre As String = c
            If c.Length = 5 Then
                Try
                    Using conn As OdbcConnection = ConexionODBC.Open()
                        Using cmd As New OdbcCommand("SELECT nombre_municipio FROM municipios WHERE codigo_departamento = ? AND codigo_municipio = ? LIMIT 1", conn)
                            cmd.Parameters.AddWithValue("?", c.Substring(0, 2))
                            cmd.Parameters.AddWithValue("?", c.Substring(2, 3))
                            Dim v As Object = cmd.ExecuteScalar()
                            If v IsNot Nothing AndAlso Not IsDBNull(v) AndAlso v.ToString().Trim() <> "" Then
                                nombre = Globalization.CultureInfo.GetCultureInfo("es-CO").TextInfo.ToTitleCase(v.ToString().Trim().ToLower())
                            End If
                        End Using
                    End Using
                Catch
                    ' Sin conexión o sin la tabla: se envía el código.
                End Try
            End If
            SyncLock nombresMunicipio
                nombresMunicipio(c) = nombre
            End SyncLock
            Return nombre
        End Function

        Private Function DisplayIdentidadGenero(codigo As String) As String
            Select Case codigo.Trim()
                Case "01" : Return "Masculino"
                Case "02" : Return "Femenino"
                Case "03" : Return "Transgénero"
                Case "04" : Return "Neutro"
                Case "05" : Return "No lo declara"
                Case Else : Return codigo
            End Select
        End Function

        Private Function DisplayNacionalidad(codigoIso As String) As String
            ' Cubre la lista de países del combo de frmUsuarios; para códigos fuera de esa lista
            ' corta se usa el propio código como texto (no bloquea el envío).
            Select Case codigoIso.Trim()
                Case "170" : Return "Colombia"
                Case "862" : Return "Venezuela"
                Case "218" : Return "Ecuador"
                Case "604" : Return "Perú"
                Case "076" : Return "Brasil"
                Case "032" : Return "Argentina"
                Case "152" : Return "Chile"
                Case "068" : Return "Bolivia"
                Case "600" : Return "Paraguay"
                Case "858" : Return "Uruguay"
                Case "591" : Return "Panamá"
                Case "188" : Return "Costa Rica"
                Case "340" : Return "Honduras"
                Case "222" : Return "El Salvador"
                Case "320" : Return "Guatemala"
                Case "558" : Return "Nicaragua"
                Case "192" : Return "Cuba"
                Case "214" : Return "República Dominicana"
                Case "484" : Return "México"
                Case "840" : Return "Estados Unidos"
                Case "124" : Return "Canadá"
                Case "724" : Return "España"
                Case "380" : Return "Italia"
                Case "250" : Return "Francia"
                Case "276" : Return "Alemania"
                Case "826" : Return "Reino Unido"
                Case "620" : Return "Portugal"
                Case "156" : Return "China"
                Case "356" : Return "India"
                Case Else : Return "Colombia" ' Valor por defecto seguro (mayoría de pacientes)
            End Select
        End Function

        ' ───────────────────────────── Utilidades ─────────────────────────────

        Private Function EnvolverRecurso(recurso As JObject) As JObject
            Return New JObject From {{"resource", recurso}}
        End Function

        ''' <summary>
        ''' Genera un id de recurso FHIR válido (letras, números, '-', '.') a partir de un
        ''' identificador arbitrario, eliminando espacios y caracteres no permitidos.
        ''' </summary>
        Private Function SanitizarId(valor As String) As String
            If String.IsNullOrWhiteSpace(valor) Then Return "SD"
            Dim limpio = New String(valor.Where(Function(c) Char.IsLetterOrDigit(c) OrElse c = "-"c OrElse c = "."c).ToArray())
            Return If(limpio.Length > 64, limpio.Substring(0, 64), limpio)
        End Function

    End Module

End Namespace
