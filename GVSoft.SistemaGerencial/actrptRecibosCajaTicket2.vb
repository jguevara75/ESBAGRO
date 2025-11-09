Imports System
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades

Public Class actrptRecibosCajaTicket2
    Private dtRecibos As DataTable = Nothing
    Private Shared sSentenciaSql As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private drRecibos As IDataReader = Nothing

    Private _NumeroRecibo As String
    Public Property NumeroRecibo() As String
        Get
            Return (_NumeroRecibo)
        End Get
        Set(ByVal value As String)
            _NumeroRecibo = value
        End Set
    End Property
    Private Sub actrptRecibosCajaTicket2_ReportStart(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart
        Dim intLblIncr As Integer
        Dim dtAgencia As DataTable = Nothing
        Try
            dtAgencia = RNAgencias.ObtieneAgenciaxCodigo(lngRegAgencia)
            If dtAgencia IsNot Nothing Then
                If dtAgencia.Rows.Count > 0 Then
                    Label127.Text = dtAgencia.Rows(0)("descripcion")
                    'Label136.Text = "DIRECCION: " & dtAgencia.Rows(0)("direccion")
                    Label136.Text = dtAgencia.Rows(0)("direccion")
                    'Label137.Text = "TELEFONO: " & dtAgencia.Rows(0)("telefono")
                    Label137.Text = dtAgencia.Rows(0)("telefono")
                    Label138.Text = "RUC: " & dtAgencia.Rows(0)("Ruc")
                End If
            End If
            lblNombreUsuario.Visible = False

            'If RNEmpresa.ObtieneAutorizacionDgiEmprea().Trim().Length > 0 Then
            '    Label24.Text = "AUT. DGI:" & RNEmpresa.ObtieneAutorizacionDgiEmprea()
            '    Label24.Visible = True
            'End If

            lblNombreUsuario.Text = RNFacturas.ObtieneNombreUsuarioxNumeroFactura(strNumeroFact)
            lblNombreUsuario.Visible = True

            If strTipoVenta = "CREDITO" Then
                lnlFirma.Visible = True
                lblFirmaCliente.Visible = True
            End If
            lblDia.Text = intDiaFact
            lblMes.Text = strMesFact
            lblAnio.Text = lngYearFact
            lblNombreCliente.Text = UCase(strClienteFact)
            lblImpresion.Text = System.DateTime.Now.ToString()
            '  lblMontoRecibo.Text = strDireccionClienteFact
            'lblVenta.Text = strTipoVenta

            ObtieneDTInformacionRecibo()
            If Not dtRecibos Is Nothing Then
                If dtRecibos.Rows.Count > 0 Then
                    'Label.Text = dtRecibos.Rows(0).Item("fecha")
                    'Label1.Text = dtRecibos.Rows(0).Item("NumeroRecibido")
                    ' lblMes.Text = dtRecibos.Rows(0).Item("CodigoCliente")
                    'Label4.Text = NumPalabra(dtRecibos.Rows(0).Item("MontoRecibo"))
                    'Label5.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    lblMontoRecibo.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    'Label49.Text = dtRecibos.Rows(0).Item("cta_contable")
                    'Label50.Text = dtRecibos.Rows(0).Item("numchqtarj")
                    'Label51.Text = dtRecibos.Rows(0).Item("nombrebanco")
                    'lblNoDeposito.Text = dtRecibos.Rows(0).Item("NoDeposito")
                    'Label52.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    'Label53.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    lblNumeroRecibo.Text = dtRecibos.Rows(0).Item("NumeroRecibo")
                    lblNombreCliente.Text = dtRecibos.Rows(0).Item("NombreCliente")
                    lblNombreUsuario.Text = dtRecibos.Rows(0).Item("NombreUsuario")
                    lblDia.Text = dtRecibos.Rows(0).Item("Dia")
                    lblMes.Text = dtRecibos.Rows(0).Item("Mes")
                    lblAnio.Text = dtRecibos.Rows(0).Item("Anio")
                    'Label41.Text = dtRecibos.Rows(0).Item("reciboprov")
                    If dtRecibos.Rows(0).Item("ANULADO") = "ANULADO" Then
                        lblEstadoRecibo.Visible = True
                    End If
                    'txtAnio.Text = dtRecibos.Rows(0).Item("Anio")
                End If
            End If

            'lblRetencion.Text = Format(dblRetencion, "#,##0.#0")
            'Label150.Text = UCase(strVendedor)
            'Label103.Text = "U$ " & CStr(Format(dblSubtotal, "#,##0.#0"))  // TipoCambio
            'Label104.Text = "U$ " & CStr(Format(dblImpuesto, "#,##0.#0"))  // TipoCambio
            'Label105.Text = "U$ " & CStr(Format(dblRetencion, "#,##0.#0")) // TipoCambio
            'Label106.Text = "U$ " & CStr(Format(dblTotal, "#,##0.#0"))     // TipoCambio
            'lblRucCliente.Text = strRuc
            'lblIva.Text = Format(dblImpuesto, "#,##0.#0")
            'Label103.Text = Format(dblSubtotal, "#,##0.#0")
            ' Label104.Text = Format(dblImpuesto, "#,##0.#0")
            ' Label105.Text = Format(dblRetencion, "#,##0.#0")
            'Label106.Text = Format(dblTotal, "#,##0.#0")
            ' lblPago.Text = Format(dblTotalPagar, "#,##0.#0")
            'lblCambio.Text = Format(dblCambio, "#,##0.#0")
            'If Microsoft.VisualBasic.Right(strNumeroFact, 1) = "C" Then
            '    strNumeroFact = strNumeroFact.Substring(0, strNumeroFact.Length - 1)
            'End If
            'Label107.Text = strNumeroFact
            'Label108.Text = strValorFactCOR
            '  Label109.Text = "T/C  " & CStr(dblTipoCambio)
            intLblIncr = 0
            'Dim total As Integer = 0
            'For intIncr = 0 To 13
            'If arrContado(intIncr, 0) = "" Then
            'Exit For
            'End If
            'For intIncr2 = 0 To 6
            'intLblIncr = intLblIncr + 1
            'dtR("Codigo") = arrContado(intIncr, intIncr2)
            'If intIncr2 = 5 Then
            'If lblCollection(intLblIncr).text = "Si" Then
            'lblCollection(intLblIncr).text = "*"
            'End If
            'End If
            'Next intIncr2
            'total = total + 1
            'Next intIncr
            'Label129.Text = total

            'Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom
            'Me.PageSettings.PaperHeight = 11.0F
            'Me.PageSettings.PaperWidth = 8.5F

            Me.Document.Printer.PrinterName = ""
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "RNRecibos"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            Exit Sub
        End Try
    End Sub

    Private Sub ObtieneDTInformacionRecibo()
        Try
            dtRecibos = RNRecibos.ObtenerDTInformacionRecibo(NumeroRecibo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "RNRecibos"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
        End Try
    End Sub

    Private Sub actrptRecibosCajaTicket2_ReportEnd(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportEnd

        Try
            Me.Document.Print(True, False)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "RNRecibos"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            Exit Sub
        End Try
        'Descomentar


        'POPOPEN$ = Chr$(27) + Chr$(112) + Chr$(0) + Chr$(50) + Chr$(250)
        'cash drawer tm-u210----> 27,112,0,25,250 	
        'cash drawer tm-u220----> 27,112,0,25,250 OR 27,112 	

        ' Print(1, Chr(27), Chr(112), Chr(48), Chr(20), Chr(200))

        'Funcionando OK para abrir caja
        'Print(Chr(27) & Chr(112) & Chr(0))


        'PrintLine(1, Chr(27) + Chr(112) + Chr(0) + Chr(25) + Chr(250))
    End Sub

End Class
