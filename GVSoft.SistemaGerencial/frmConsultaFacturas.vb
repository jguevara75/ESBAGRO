

Imports System.Collections.Generic
Imports DevExpress.XtraEditors
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades
Imports Microsoft.Reporting.WinForms

Public Class frmConsultaFacturas
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmConsultaFacturas"

    Private Sub frmConsultaFacturas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            deFechaInicio.EditValue = New Date(Now.Year, Now.Month, 1)
            deFechaFin.EditValue = New Date(Now.Year, Now.Month, Now.Day)
            CargarClienteActivos()
            CargarFacturasTodas()
            CargarTipoFactura()
            ConfigurarGrid()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub
    Private Sub ConfigurarGrid()
        Try
            If intTipoFactura = ENTipoFactura.FACTURA_CONTADO_ANULACION Or intTipoFactura = ENTipoFactura.FACTURA_CREDITO_ANULACION Then
                gvFacturas.Columns(0).Visible = True
                gvFacturas.Columns(0).VisibleIndex = 1
            End If

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try

    End Sub
    Private Sub CargarFacturasTodas()
        Dim lnTipoFactura As Integer = -1
        Try
            If cmbTipoFactura.SelectedIndex = -1 Then
                lnTipoFactura = -1
            Else
                lnTipoFactura = SUConversiones.ConvierteAInt(cmbTipoFactura.SelectedValue)
            End If
            gcvFacturas.DataSource = RNFacturas.ObtenerFacturasTodas(Format(deFechaInicio.EditValue, "yyyyMMdd"), Format(deFechaFin.EditValue, "yyyyMMdd"), lnTipoFactura, SUConversiones.ConvierteAInt(cmbCliente.SelectedValue))

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub
    Private Sub CargarClienteActivos()
        Dim dtDatos As DataTable = New DataTable
        Try
            dtDatos = RNCliente.ObtieneClienteDeContado()
            cmbCliente.DataSource = RNCliente.ObtieneClientesActivos()
            cmbCliente.ValueMember = "registro"
            cmbCliente.DisplayMember = "nombre"
            cmbCliente.SelectedIndex = -1
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub
    Private Sub CargarTipoFactura()
        Dim dtDatos As DataTable = New DataTable
        Try
            dtDatos = RNFacturas.ObtenerTipoFactura()
            cmbTipoFactura.DataSource = dtDatos
            cmbTipoFactura.ValueMember = "IdTipoFactura"
            cmbTipoFactura.DisplayMember = "DesTipoFactura"
            cmbTipoFactura.SelectedIndex = -1
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub
    Private Sub deFechaInicio_EditValueChanged(sender As Object, e As EventArgs) Handles deFechaInicio.EditValueChanged
        Try
            CargarFacturasTodas()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub

    Private Sub deFechaFin_EditValueChanged(sender As Object, e As EventArgs) Handles deFechaFin.EditValueChanged
        Try
            CargarFacturasTodas()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub

    Private Sub cmbCliente_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbCliente.SelectedValueChanged
        Try
            CargarFacturasTodas()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub

    Private Sub cmbTipoFactura_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbTipoFactura.SelectedValueChanged
        Try
            CargarFacturasTodas()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub
    Private Sub CargarDetalleFacturas(ByVal pnIdFactura As Integer)
        Dim lstDetalleFact As List(Of SEDetalleFacturas) = Nothing
        Dim objDetalleFact As SEDetalleFacturas
        Dim i As Integer = 0
        Dim dtDatos As DataTable = Nothing
        Dim objMaestroFactura As SEEncabezadoFacturas
        Try
            objMaestroFactura = New SEEncabezadoFacturas()
            dtDatos = RNFacturas.ObtieneDatosFacturasxIdFactura(pnIdFactura)
            objDetalleFact = New SEDetalleFacturas()
            lstDetalleFact = New List(Of SEDetalleFacturas)



            If SUFunciones.ValidaDataTable(dtDatos) Then
                If SUConversiones.ConvierteAInt(dtDatos.Rows(0)("status")) = 1 Then
                    MsgBox("Error: Factura ya fue anulada " & dtDatos.Rows(0)("numero"), MsgBoxStyle.Critical, sNombreMetodo)
                    Return
                End If
                objMaestroFactura.numero = dtDatos.Rows(0)("numero")
                objMaestroFactura.registro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("registro"))
                objMaestroFactura.cliregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("cliregistro"))
                objMaestroFactura.agenregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("agenregistro"))
                objMaestroFactura.fechaingreso = dtDatos.Rows(0)("agenregistro")
                objMaestroFactura.numfechaing = dtDatos.Rows(0)("numfechaing")
                objMaestroFactura.FechaIngresoReg = dtDatos.Rows(0)("FechaIngresoReg")
                objMaestroFactura.numfechaanul = SUConversiones.ConvierteAInt(Format(New Date(Now.Year, Now.Month, Now.Day), "yyyyMMdd"))
                objMaestroFactura.status = 1
                objMaestroFactura.subtotal = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("SubTotal"))
                objMaestroFactura.SubTotalCosto = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("SubTotalCosto"))
                objMaestroFactura.impuesto = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("impuesto"))
                objMaestroFactura.retencion = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("retencion"))
                objMaestroFactura.total = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("total"))
                objMaestroFactura.userregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("userregistro"))
                objMaestroFactura.impreso = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("impreso"))
                objMaestroFactura.deptregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("deptregistro"))
                objMaestroFactura.negregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("negregistro"))
                objMaestroFactura.tipofactura = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("tipofactura"))
                objMaestroFactura.diascredito = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("diascredito"))
                objMaestroFactura.tipocambio = SUConversiones.ConvierteADecimal(dtDatos.Rows(0)("tipocambio"))
                objMaestroFactura.NumeroArqueo = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("NumeroArqueo"))
                objMaestroFactura.Direccion = dtDatos.Rows(0)("Direccion")
                objMaestroFactura.IdMonedaFactura = SUConversiones.ConvierteAInt(dtDatos.Rows(0)("IdMoneda"))

                If intTipoFactura = ENTipoFactura.FACTURA_CONTADO_ANULACION Or intTipoFactura = ENTipoFactura.FACTURA_CREDITO_ANULACION Then
                    objMaestroFactura.tipofactura = 1
                End If

                For i = 0 To dtDatos.Rows.Count - 1
                    objDetalleFact.registro = SUConversiones.ConvierteAInt(dtDatos.Rows(i)("registro"))
                    objDetalleFact.prodregistro = SUConversiones.ConvierteAInt(dtDatos.Rows(i)("Prodregistro"))
                    objDetalleFact.cantidad = SUConversiones.ConvierteADecimal(dtDatos.Rows(i)("Cantidad"))
                    objDetalleFact.PrecioCosto = SUConversiones.ConvierteADecimal(dtDatos.Rows(i)("PrecioCosto"))
                    objDetalleFact.precio = SUConversiones.ConvierteADecimal(dtDatos.Rows(i)("precio"))
                    objDetalleFact.valor = SUConversiones.ConvierteADecimal(dtDatos.Rows(i)("Total"))
                    objDetalleFact.FechaVence = SUConversiones.ConvierteAInt(dtDatos.Rows(i)("FechaVencimientoNum"))
                    objDetalleFact.NumeroLote = dtDatos.Rows(i)("NumeroLote")
                    lstDetalleFact.Add(New SEDetalleFacturas(objDetalleFact))
                Next
            End If
            RNFacturas.IngresaTransaccionFacturas(objMaestroFactura, lstDetalleFact, intTipoFactura)
            XtraMessageBox.Show("Factura Anulada Exitosamente. ", " Anular Facturas ", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarFacturasTodas()
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
        End Try

    End Sub
    Private Sub LlamaReporte(ByVal pnIdReporte As Integer, ByVal pnFacturaID As Integer)
        Dim lsNombreYRutaReporte As String = String.Empty
        Dim lffrmNew As frmRptRSVisor = Nothing
        Dim llocalReport As LocalReport = Nothing
        Dim lpTipo As ReportParameter = Nothing
        Dim lnIndicaImprimeENUSD As Integer = 0
        Dim lsNumeroFactura As String = "1"
        Try
            lffrmNew = New frmRptRSVisor()
            lffrmNew.ReportViewer1.ProcessingMode = ProcessingMode.Local
            Select Case pnIdReporte
                Case 1
                    lsNombreYRutaReporte = "Sistemas_Gerenciales.ImpresionTicketVenta.rdlc"
                Case 2
                    lsNombreYRutaReporte = ""
            End Select

            lnIndicaImprimeENUSD = 0

            llocalReport = lffrmNew.ReportViewer1.LocalReport
            llocalReport.ReportEmbeddedResource = lsNombreYRutaReporte

            Dim dsObtieneDatosAImprimir As New ReportDataSource()
            dsObtieneDatosAImprimir.Name = "dsListadoPrecio"
            dsObtieneDatosAImprimir.Value = RNFacturas.ExtraerFacturaDTxFacturaID(pnFacturaID)

            Dim prAgencia As New ReportParameter()
            prAgencia.Name = "lngAgencia"
            prAgencia.Values.Add(1)

            Dim prNumeroFactura As New ReportParameter()
            prNumeroFactura.Name = "strNumero"
            prNumeroFactura.Values.Add(lsNumeroFactura)

            'Dim prTipoFactura As New ReportParameter()
            'prTipoFactura.Name = "intTipoFactura"
            'prTipoFactura.Values.Add(pnTipoFactura)

            'Dim prIndicaImprimeUSD As New ReportParameter()
            'prIndicaImprimeUSD.Name = "pnIndicaImpresionENUSD"
            'prIndicaImprimeUSD.Values.Add(lnIndicaImprimeENUSD)

            Dim parameters() As ReportParameter = {prAgencia, prNumeroFactura}

            llocalReport.SetParameters(parameters)
            llocalReport.DataSources.Add(dsObtieneDatosAImprimir)

            'Refresh the report  
            lffrmNew.ReportViewer1.RefreshReport()

            lffrmNew.MdiParent = Sistemas_Gerenciales.mdifrmSistemasGerenciales.ActiveForm
            lffrmNew.Show()

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Boton OK")
        End Try
    End Sub
    Private Sub ImprimirFactura(ByVal pnIdFactura As Integer, ByVal psNumeroFactura As String, ByVal pnIdAgencia As Integer, ByVal pTipoFactura As String)
        Dim i As Integer = 0
        Dim dtDatos As DataTable = Nothing
        Dim frmNew As New actrptViewer
        Try
            'Select Case intTipoFactura
            '    Case ENTipoFactura.FACTURA_CONTADO_CONSULTAR
            '        intRptImpFactura = 12
            '    Case ENTipoFactura.FACTURA_CREDITO_CONSULTAR
            '        intRptImpFactura = 4

            'End Select
            Select Case pTipoFactura
                Case "CONTADO"
                    intRptImpFactura = 12
                Case "CREDITO"
                    intRptImpFactura = 4

            End Select
            LlamaReporte(1, pnIdFactura)
            'strQuery = "ObtenerInformacionFacturaParaImprimirxIdFactura " & pnIdFactura
            ' frmNew.Show()
            'frmNew.WindowState = FormWindowState.Minimized
            Me.Cursor = Cursors.Default
            'frmNew.Close()
            Exit Sub

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
        End Try

    End Sub
    Private Sub btnAnular_ButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles btnAnular.ButtonClick
        Dim lsNumeroFactura As String = String.Empty
        Dim lnIdFactura As Integer = 0
        Try

            lsNumeroFactura = gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "NumeroFactura")
            lnIdFactura = gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "registro")

            If XtraMessageBox.Show("Esta seguro que quiere anular la factura " & lsNumeroFactura, "Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                'XtraMessageBox.Show("Anulando factura ")
                CargarDetalleFacturas(lnIdFactura)
            End If

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub

    Private Sub btnImpresion_ButtonClick(sender As Object, e As Controls.ButtonPressedEventArgs) Handles btnImpresion.ButtonClick
        Dim lsNumeroFactura As String = String.Empty
        Dim lnIdFactura As Integer = 0
        Dim lnIdAgencia As Integer = 0
        Dim lsTipoFactura As String = String.Empty
        Try
            lsNumeroFactura = gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "NumeroFactura")
            lnIdFactura = SUConversiones.ConvierteAInt(gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "registro"))
            lnIdAgencia = SUConversiones.ConvierteAInt(gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "agenregistro"))
            gnMonedaFactura = SUConversiones.ConvierteAInt(gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "IdMoneda"))
            lsTipoFactura = gvFacturas.GetRowCellValue(gvFacturas.FocusedRowHandle, "TipoFactura")
            strTipoVenta = lsTipoFactura
            ImprimirFactura(lnIdFactura, lsNumeroFactura, lnIdAgencia, lsTipoFactura)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, sNombreMetodo)
        End Try
    End Sub
End Class