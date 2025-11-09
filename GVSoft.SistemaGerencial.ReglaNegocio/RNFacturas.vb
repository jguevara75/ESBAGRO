Imports System.Data
Imports System.Data.Common
Imports System.Data.SqlClient
Imports System.Windows.Forms
Imports GVSoft.SistemaGerencial.AccesoDatos
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades
Public Class RNFacturas
    Private Shared sSentenciaSql = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared NombreClase As String = "RNFacturas"
    Public Shared Function ExtraerFacturaDTxFacturaID(ByVal FacturaID As Integer) As DataTable

        Try
            Return ADFacturas.ExtraerFacturaDTxFacturaID(FacturaID)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ExtraerFacturaDT(ByVal RegistroAgencia As Integer, ByVal strNumeroFact As String,
                                             ByVal pnIndicaImpresionENUSD As Integer) As DataTable

        Try
            Return ADFacturas.ExtraerFacturaDT(RegistroAgencia, strNumeroFact, pnIndicaImpresionENUSD)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ObtenerFacturasTodas(ByVal FechaInicio As String, ByVal FechaFin As String, ByVal IdTipoFactura As Integer, ByVal IdCliente As Integer) As DataTable
        Dim dtResultados As DataTable = Nothing
        Try
            dtResultados = ADFacturas.ObtenerFacturasTodas(FechaInicio, FechaFin, IdTipoFactura, IdCliente)
            Return dtResultados
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ObtenerTipoFactura() As DataTable
        Dim dtResultados As DataTable = Nothing
        Try
            dtResultados = ADFacturas.ObtenerTipoFactura()
            Return dtResultados
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ObtieneDatosFacturasxIdFactura(ByVal IdFactura As Integer) As DataTable
        Dim dtResultados As DataTable = Nothing
        Try
            dtResultados = ADFacturas.ObtieneDatosFacturasxIdFactura(IdFactura)
            Return dtResultados
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function VerificaNumeroFactura(ByVal psNumeroFactura As String, ByVal pnIdUsuario As Integer, _
                                                ByVal psFechaInicio As String, ByVal psFechaFin As String) As Object()
        Dim Resultado As Object() = New Object(4) {}
        Dim dtVerificaFactura As DataTable = Nothing
        Dim ldFechaFactura As Date = Nothing
        Dim ldFechaInicio As Date = Nothing
        Dim ldFechaFin As Date = Nothing
        Try
            Resultado(0) = 0
            Resultado(1) = String.Empty
            Resultado(2) = 0
            Resultado(3) = String.Empty
            ldFechaInicio = SUConversiones.ConvierteADate(psFechaInicio)
            ldFechaFin = SUConversiones.ConvierteADate(psFechaFin)
            dtVerificaFactura = ADFacturas.VerificaNumeroFactura(psNumeroFactura)
            If Not (dtVerificaFactura Is Nothing) Then
                If dtVerificaFactura.Rows.Count > 0 Then
                    For i = 0 To dtVerificaFactura.Rows.Count - 1
                        If SUConversiones.ConvierteAInt(dtVerificaFactura.Rows(i).Item("IdUsuario")) <> pnIdUsuario Then
                            Resultado(0) = 1
                            Resultado(1) = "El usuario asignado a la factura no corresponde al usuario actual"
                        End If
                        If SUConversiones.ConvierteAInt(dtVerificaFactura.Rows(i).Item("NumeroArqueo")) <> 0 Then
                            Resultado(0) = 1
                            Resultado(1) = "Esta factura ya fué tomada en cuenta en otro Arqueo, favor revisar"
                        End If
                        If SUConversiones.ConvierteAInt(dtVerificaFactura.Rows(i).Item("EstadoDocumento")) <> 0 Then
                            Resultado(0) = 1
                            Resultado(1) = "La factura no está activa y no puede ser tomada en cuenta para el Arqueo, favor revisar"
                        End If
                        ldFechaFactura = SUConversiones.ConvierteADate(dtVerificaFactura.Rows(i).Item("FechaDocumento"))
                        If Not (ldFechaFactura >= ldFechaInicio) And (ldFechaFactura <= ldFechaFin) Then
                            Resultado(0) = 1
                            Resultado(1) = "Factura no fué realizada en la fecha de cuadre"
                        End If
                    Next
                Else
                    Resultado(0) = 1
                    Resultado(1) = "No existe factura"
                End If
            Else
                Resultado(0) = 1
                Resultado(1) = "No existe factura"
            End If

            Return Resultado
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Resultado(2) = 1
            Resultado(3) = ex.Message()
            Throw ex
        End Try
    End Function

    Public Shared Function UbicarPendientes(ByVal RegistroAgencia As Integer, ByVal TipoFact As Integer) As IDataReader

        Try
            Return ADFacturas.UbicarPendientes(RegistroAgencia, TipoFact)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ActualizarConsecutivoFacturaRapida(ByVal pnRegistroAgencia As Integer, ByVal psSerie As String) As Integer
        Try
            Return ADFacturas.ActualizaConsecutivoFacturaRapida(pnRegistroAgencia, psSerie)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneConsecutivoFacturaRapida(ByVal pnRegistroAgencia As Integer, ByVal psSerie As String) As Integer
        Try
            Return ADFacturas.ObtieneConsecutivoFacturaRapida(pnRegistroAgencia, psSerie)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ExtraerFactura(ByVal RegistroAgencia As Integer, ByVal strNumeroFact As String, ByVal TipoFact As Integer) As IDataReader

        Try
            Return ADFacturas.ExtraerFactura(RegistroAgencia, strNumeroFact, TipoFact)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneSeriexSucursal(ByVal IdAgencia As Integer, ByVal IdTipoFactura As Integer) As DataTable
        Dim dtResultados As DataTable = Nothing
        Try
            Select Case IdTipoFactura
                Case RNENTipoFactura.FACTURA_CONTADO, RNENTipoFactura.FACTURA_CONTADO_IMPRESION, RNENTipoFactura.FACTURA_CONTADO_ANULACION, RNENTipoFactura.FACTURA_CONTADO_MANUAL, RNENTipoFactura.FACTURA_CONTADO_CONSULTAR
                    dtResultados = ADFacturas.ObtieneSeriexSucursal(IdAgencia, 1)
                Case RNENTipoFactura.FACTURA_CREDITO, RNENTipoFactura.FACTURA_CREDITO_IMPRESION, RNENTipoFactura.FACTURA_CREDITO_ANULACION, RNENTipoFactura.FACTURA_CREDITO_MANUAL, RNENTipoFactura.FACTURA_CREDITO_CONSULTAR
                    dtResultados = ADFacturas.ObtieneSeriexSucursal(IdAgencia, 4)

            End Select
            Return dtResultados
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ObtieneSeriexSucursalDR(ByVal IdAgencia As Integer, ByVal IdTipoFactura As Integer) As IDataReader
        Dim dtrDatos As IDataReader = Nothing
        Try
            Select Case IdTipoFactura
                Case RNENTipoFactura.FACTURA_CONTADO, RNENTipoFactura.FACTURA_CONTADO_IMPRESION, RNENTipoFactura.FACTURA_CONTADO_ANULACION, RNENTipoFactura.FACTURA_CONTADO_MANUAL, RNENTipoFactura.FACTURA_CONTADO_CONSULTAR
                    dtrDatos = ADFacturas.ObtieneSeriexSucursalDR(IdAgencia, 1)
                Case RNENTipoFactura.FACTURA_CREDITO, RNENTipoFactura.FACTURA_CREDITO_IMPRESION, RNENTipoFactura.FACTURA_CREDITO_ANULACION, RNENTipoFactura.FACTURA_CREDITO_MANUAL, RNENTipoFactura.FACTURA_CREDITO_CONSULTAR
                    dtrDatos = ADFacturas.ObtieneSeriexSucursalDR(IdAgencia, 4)

            End Select
            Return dtrDatos
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Sub CargarComboSerieCbbx(ByVal ComboSerie As ComboBox, ByVal IdAgencia As Integer, ByVal IdTipoFactura As Integer)
        'Dim dtSerie As DataTable = Nothing
        Dim dtrDatos As IDataReader = Nothing
        Dim IndicaObtieneRegistro As Integer = 0
        Try
            'dtSerie = ObtieneSeriexSucursal(IdAgencia, IdTipoFactura)
            'ComboSerie.DataSource = dtSerie
            'ComboSerie.DisplayMember = "Descripcion"
            'ComboSerie.ValueMember = "IdSerie"
            'If dtSerie IsNot Nothing Then
            '    If dtSerie.Rows.Count > 0 Then
            '        ComboSerie.SelectedValue = 0
            '    End If
            '    ' ComboSerie.SelectedValue = -1
            'End If
            dtrDatos = Nothing
            dtrDatos = ObtieneSeriexSucursalDR(IdAgencia, IdTipoFactura)
            'If dtrDatos Is Nothing Then
            '    MsgBox("No se pudo obtener la serie para los recibos ", MsgBoxStyle.Critical, "Recibos ")
            '    (New Throw) 
            '    Exit Sub
            'End If
            ComboSerie.Items.Clear()
            If dtrDatos IsNot Nothing Then
                While dtrDatos.Read
                    ComboSerie.Items.Add(dtrDatos.Item("Descripcion"))
                    IndicaObtieneRegistro = 1
                End While
                'End If
                If IndicaObtieneRegistro = 1 Then
                    If ComboSerie.Items.Count > 0 Then
                        ComboSerie.SelectedIndex = 0
                    End If

                End If
                dtrDatos = Nothing

            End If


        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
            Return
        End Try
    End Sub
    Public Shared Function UbicarFacturas(ByVal RegistroAgencia As Integer, ByVal strNumeroFact As String) As IDataReader

        Try
            Return ADFacturas.UbicarFacturas(RegistroAgencia, strNumeroFact)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Function FormateaNumeroFactura(ByVal pnTipoFactra As Integer, ByVal psSerie As String, ByVal psNumeroFactura As String) As String
        Dim lsNumeroFactura As String = String.Empty
        Try
            If psNumeroFactura.Trim().Length > 0 Then
                If IsNumeric(psNumeroFactura.Trim().Substring(0, 1)) Then
                    If IsNumeric(psNumeroFactura.Trim().Substring(psNumeroFactura.Trim().Length - 1, 1)) Then
                        lsNumeroFactura = psSerie & Format(SUConversiones.ConvierteAInt(psNumeroFactura), "0000000")
                    Else
                        lsNumeroFactura = psSerie & Format(SUConversiones.ConvierteAInt(psNumeroFactura.Trim().Substring(0, psNumeroFactura.Trim.Length - 1)), "0000000")
                    End If
                Else
                    lsNumeroFactura = psNumeroFactura
                End If

                Select Case pnTipoFactra
                    Case RNENTipoFactura.FACTURA_CREDITO, RNENTipoFactura.FACTURA_CREDITO_IMPRESION, RNENTipoFactura.FACTURA_CREDITO_ANULACION,
                         RNENTipoFactura.FACTURA_CREDITO_MANUAL, RNENTipoFactura.FACTURA_CREDITO_CONSULTAR
                        If IsNumeric(lsNumeroFactura.Trim().Substring(lsNumeroFactura.Trim().Length - 1, 1)) Then
                            lsNumeroFactura = lsNumeroFactura & "C"
                        End If

                End Select
            End If

            Return lsNumeroFactura
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Sub IngresaTransaccionFacturas(ByVal objMaestroFacturas As SEEncabezadoFacturas, ByVal lstDetalleFactura As List(Of SEDetalleFacturas), ByVal intTipoFactura As Integer)
        Try
            ADFacturas.IngresaTransaccionFacturas(objMaestroFacturas, lstDetalleFactura, intTipoFactura)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Sub
    Public Shared Function ObtieneNombreUsuarioxNumeroFactura(ByVal psNumerFactura As String) As String
        Try
            Return ADFacturas.ObtieneNombreUsuarioxNumeroFactura(psNumerFactura)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function
    Public Shared Function ValidaPermisoVerCosto(ByVal psUsuario As Integer) As Integer
        Try
            Return ADFacturas.ValidaPermisoVercosto(psUsuario)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ValidaPermisoFacturarBajoCosto(ByVal psUsuario As Integer) As Integer
        Try
            Return ADFacturas.ValidaPermisoFacturarBajoCosto(psUsuario)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ValidaPermisoFacturarClienteSinDisponible(ByVal psUsuario As Integer) As Integer
        Try
            Return ADFacturas.ValidaPermisoFacturarClienteSinDisponible(psUsuario)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ValidaPermisoFacturarClienteConFacturasPendiente(ByVal psUsuario As Integer) As Integer
        Try
            Return ADFacturas.ValidaPermisoFacturarClienteConFacturasPendiente(psUsuario)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

    Public Shared Function ValidaPermisoCambioPrecioCredito(ByVal psUsuario As Integer) As Integer
        Try
            Return ADFacturas.ValidaPermisoCambioPrecioCredito(psUsuario)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = NombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SDError.IngresarError(objError)
            Throw ex
        End Try
    End Function

End Class

