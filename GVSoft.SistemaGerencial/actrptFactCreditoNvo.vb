Imports System
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades
Imports GVSoft.SistemaGerencial.Entidades

Public Class actrptFactCreditoNvo
    Inherits DataDynamics.ActiveReports.ActiveReport
    Private Shared sSentenciaSql As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

#Region "ActiveReports Designer generated code"
    Private WithEvents PageHeader As DataDynamics.ActiveReports.PageHeader = Nothing
    Private WithEvents Detail As DataDynamics.ActiveReports.Detail = Nothing
    Private WithEvents PageFooter As DataDynamics.ActiveReports.PageFooter = Nothing
    Private Label2 As DataDynamics.ActiveReports.Label = Nothing
    Private Label3 As DataDynamics.ActiveReports.Label = Nothing
    Private Label4 As DataDynamics.ActiveReports.Label = Nothing
    Private Label As DataDynamics.ActiveReports.Label = Nothing
    Private Label1 As DataDynamics.ActiveReports.Label = Nothing
    Private Label5 As DataDynamics.ActiveReports.Label = Nothing
    Private Label6 As DataDynamics.ActiveReports.Label = Nothing
    Private Label7 As DataDynamics.ActiveReports.Label = Nothing
    Private Label8 As DataDynamics.ActiveReports.Label = Nothing
    Private Label9 As DataDynamics.ActiveReports.Label = Nothing
    Private Label10 As DataDynamics.ActiveReports.Label = Nothing
    Private Label11 As DataDynamics.ActiveReports.Label = Nothing
    Private Label12 As DataDynamics.ActiveReports.Label = Nothing
    Private Label13 As DataDynamics.ActiveReports.Label = Nothing
    Private Label14 As DataDynamics.ActiveReports.Label = Nothing
    Private Label191 As DataDynamics.ActiveReports.Label = Nothing
    Private Label192 As DataDynamics.ActiveReports.Label = Nothing
    Private Label193 As DataDynamics.ActiveReports.Label = Nothing
    Private Label194 As DataDynamics.ActiveReports.Label = Nothing
    Private Label196 As DataDynamics.ActiveReports.Label = Nothing
    Private Label197 As DataDynamics.ActiveReports.Label = Nothing
    Private Label198 As DataDynamics.ActiveReports.Label = Nothing
    Private Label199 As DataDynamics.ActiveReports.Label = Nothing
    Private WithEvents Label15 As DataDynamics.ActiveReports.Label
    Private Label200 As DataDynamics.ActiveReports.Label = Nothing
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(actrptFactCreditoNvo))
        Me.Detail = New DataDynamics.ActiveReports.Detail()
        Me.Label9 = New DataDynamics.ActiveReports.Label()
        Me.Label10 = New DataDynamics.ActiveReports.Label()
        Me.Label11 = New DataDynamics.ActiveReports.Label()
        Me.Label12 = New DataDynamics.ActiveReports.Label()
        Me.Label13 = New DataDynamics.ActiveReports.Label()
        Me.Label14 = New DataDynamics.ActiveReports.Label()
        Me.Label15 = New DataDynamics.ActiveReports.Label()
        Me.Label191 = New DataDynamics.ActiveReports.Label()
        Me.Label192 = New DataDynamics.ActiveReports.Label()
        Me.Label193 = New DataDynamics.ActiveReports.Label()
        Me.Label194 = New DataDynamics.ActiveReports.Label()
        Me.Label197 = New DataDynamics.ActiveReports.Label()
        Me.Label198 = New DataDynamics.ActiveReports.Label()
        Me.Label199 = New DataDynamics.ActiveReports.Label()
        Me.Label200 = New DataDynamics.ActiveReports.Label()
        Me.Label196 = New DataDynamics.ActiveReports.Label()
        Me.PageHeader = New DataDynamics.ActiveReports.PageHeader()
        Me.Label2 = New DataDynamics.ActiveReports.Label()
        Me.Label3 = New DataDynamics.ActiveReports.Label()
        Me.Label4 = New DataDynamics.ActiveReports.Label()
        Me.Label = New DataDynamics.ActiveReports.Label()
        Me.Label1 = New DataDynamics.ActiveReports.Label()
        Me.Label5 = New DataDynamics.ActiveReports.Label()
        Me.Label6 = New DataDynamics.ActiveReports.Label()
        Me.Label7 = New DataDynamics.ActiveReports.Label()
        Me.Label8 = New DataDynamics.ActiveReports.Label()
        Me.PageFooter = New DataDynamics.ActiveReports.PageFooter()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label191, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label192, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label193, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label194, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label197, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label198, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label199, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label200, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label196, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.ColumnSpacing = 0!
        Me.Detail.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label9, Me.Label10, Me.Label11, Me.Label12, Me.Label13, Me.Label14, Me.Label15})
        Me.Detail.Height = 0.2812502!
        Me.Detail.Name = "Detail"
        '
        'Label9
        '
        Me.Label9.DataField = "Cantidad"
        Me.Label9.Height = 0.1875!
        Me.Label9.HyperLink = Nothing
        Me.Label9.Left = 0.507!
        Me.Label9.Name = "Label9"
        Me.Label9.Style = "ddo-char-set: 1; text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label9.Text = ""
        Me.Label9.Top = 0.042!
        Me.Label9.Width = 0.5625!
        '
        'Label10
        '
        Me.Label10.DataField = "CadigoUnidad"
        Me.Label10.Height = 0.1875!
        Me.Label10.HyperLink = Nothing
        Me.Label10.Left = 1.475!
        Me.Label10.Name = "Label10"
        Me.Label10.Style = "ddo-char-set: 1; font-size: 11.25pt; font-family: Arial"
        Me.Label10.Text = ""
        Me.Label10.Top = 0.042!
        Me.Label10.Width = 0.5625!
        '
        'Label11
        '
        Me.Label11.DataField = "codigoProducto"
        Me.Label11.Height = 0.1875!
        Me.Label11.HyperLink = Nothing
        Me.Label11.Left = 2.112!
        Me.Label11.Name = "Label11"
        Me.Label11.Style = "ddo-char-set: 1; font-size: 11.25pt; font-family: Arial"
        Me.Label11.Text = ""
        Me.Label11.Top = 0.042!
        Me.Label11.Width = 0.7420001!
        '
        'Label12
        '
        Me.Label12.DataField = "DesProducto"
        Me.Label12.Height = 0.1875!
        Me.Label12.HyperLink = Nothing
        Me.Label12.Left = 2.885!
        Me.Label12.Name = "Label12"
        Me.Label12.Style = "ddo-char-set: 1; font-size: 11.25pt; font-family: Arial"
        Me.Label12.Text = ""
        Me.Label12.Top = 0.042!
        Me.Label12.Width = 3.0!
        '
        'Label13
        '
        Me.Label13.DataField = "Precio"
        Me.Label13.Height = 0.1875!
        Me.Label13.HyperLink = Nothing
        Me.Label13.Left = 5.939!
        Me.Label13.Name = "Label13"
        Me.Label13.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label13.Text = ""
        Me.Label13.Top = 0.042!
        Me.Label13.Width = 0.875!
        '
        'Label14
        '
        Me.Label14.DataField = "Valor"
        Me.Label14.Height = 0.1875!
        Me.Label14.HyperLink = Nothing
        Me.Label14.Left = 6.9065!
        Me.Label14.Name = "Label14"
        Me.Label14.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label14.Text = ""
        Me.Label14.Top = 0.04200001!
        Me.Label14.Width = 0.8!
        '
        'Label15
        '
        Me.Label15.Height = 0.1875!
        Me.Label15.HyperLink = Nothing
        Me.Label15.Left = 7.7495!
        Me.Label15.Name = "Label15"
        Me.Label15.Style = "text-align: center; font-size: 8.25pt; font-family: Courier New"
        Me.Label15.Text = " "
        Me.Label15.Top = 0.042!
        Me.Label15.Visible = False
        Me.Label15.Width = 0.125!
        '
        'Label191
        '
        Me.Label191.DataField = "SubTotal"
        Me.Label191.Height = 0.1875!
        Me.Label191.HyperLink = Nothing
        Me.Label191.Left = 6.884!
        Me.Label191.Name = "Label191"
        Me.Label191.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label191.Text = ""
        Me.Label191.Top = 0.31!
        Me.Label191.Width = 0.8125!
        '
        'Label192
        '
        Me.Label192.DataField = "Impuesto"
        Me.Label192.Height = 0.1875!
        Me.Label192.HyperLink = Nothing
        Me.Label192.Left = 6.884!
        Me.Label192.Name = "Label192"
        Me.Label192.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label192.Text = ""
        Me.Label192.Top = 0.5499998!
        Me.Label192.Width = 0.8125!
        '
        'Label193
        '
        Me.Label193.DataField = "Total"
        Me.Label193.Height = 0.1875!
        Me.Label193.HyperLink = Nothing
        Me.Label193.Left = 6.884!
        Me.Label193.Name = "Label193"
        Me.Label193.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label193.Text = ""
        Me.Label193.Top = 0.7799999!
        Me.Label193.Width = 0.8125!
        '
        'Label194
        '
        Me.Label194.Height = 0.1500001!
        Me.Label194.HyperLink = Nothing
        Me.Label194.Left = 0.692!
        Me.Label194.Name = "Label194"
        Me.Label194.Style = "text-align: left; font-weight: bold; font-size: 9pt; font-family: Arial"
        Me.Label194.Text = "ESTE IMPORTE ES CON MANTENIMIENTO DE VALOR"
        Me.Label194.Top = 0.878!
        Me.Label194.Width = 5.125!
        '
        'Label197
        '
        Me.Label197.Height = 0.1875!
        Me.Label197.HyperLink = Nothing
        Me.Label197.Left = 6.884!
        Me.Label197.Name = "Label197"
        Me.Label197.Style = "text-align: right; font-size: 11.25pt; font-family: Arial"
        Me.Label197.Text = ""
        Me.Label197.Top = 0.938!
        Me.Label197.Visible = False
        Me.Label197.Width = 0.8125!
        '
        'Label198
        '
        Me.Label198.Height = 0.1875!
        Me.Label198.HyperLink = Nothing
        Me.Label198.Left = 6.634!
        Me.Label198.Name = "Label198"
        Me.Label198.Style = "text-align: right; font-size: 9pt; font-family: Arial"
        Me.Label198.Text = "C$"
        Me.Label198.Top = 0.31!
        Me.Label198.Width = 0.25!
        '
        'Label199
        '
        Me.Label199.Height = 0.1875!
        Me.Label199.HyperLink = Nothing
        Me.Label199.Left = 6.634!
        Me.Label199.Name = "Label199"
        Me.Label199.Style = "text-align: right; font-size: 9pt; font-family: Arial"
        Me.Label199.Text = "C$"
        Me.Label199.Top = 0.5499998!
        Me.Label199.Width = 0.25!
        '
        'Label200
        '
        Me.Label200.Height = 0.1875!
        Me.Label200.HyperLink = Nothing
        Me.Label200.Left = 6.634!
        Me.Label200.Name = "Label200"
        Me.Label200.Style = "text-align: right; font-size: 9pt; font-family: Arial"
        Me.Label200.Text = "C$"
        Me.Label200.Top = 0.7799999!
        Me.Label200.Width = 0.25!
        '
        'Label196
        '
        Me.Label196.DataField = "Numero"
        Me.Label196.Height = 0.1875!
        Me.Label196.HyperLink = Nothing
        Me.Label196.Left = 7.062!
        Me.Label196.Name = "Label196"
        Me.Label196.Style = "text-align: right; font-size: 9pt; font-family: Arial"
        Me.Label196.Text = "Label196"
        Me.Label196.Top = 0.212!
        Me.Label196.Width = 0.8125!
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label2, Me.Label3, Me.Label4, Me.Label, Me.Label1, Me.Label5, Me.Label6, Me.Label7, Me.Label8, Me.Label196})
        Me.PageHeader.Height = 2.322917!
        Me.PageHeader.Name = "PageHeader"
        '
        'Label2
        '
        Me.Label2.DataField = "DiaFactura"
        Me.Label2.Height = 0.15!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 5.812!
        Me.Label2.Name = "Label2"
        Me.Label2.Style = "text-align: center; font-size: 9pt"
        Me.Label2.Text = "Label2"
        Me.Label2.Top = 0.8700001!
        Me.Label2.Width = 0.5!
        '
        'Label3
        '
        Me.Label3.DataField = "MesFactura"
        Me.Label3.Height = 0.15!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 6.487!
        Me.Label3.Name = "Label3"
        Me.Label3.Style = "text-align: center; font-size: 9pt"
        Me.Label3.Text = "Label3"
        Me.Label3.Top = 0.8700001!
        Me.Label3.Width = 0.5!
        '
        'Label4
        '
        Me.Label4.DataField = "AnioFactura"
        Me.Label4.Height = 0.15!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 7.244!
        Me.Label4.Name = "Label4"
        Me.Label4.Style = "text-align: center; font-size: 9pt"
        Me.Label4.Text = "Label4"
        Me.Label4.Top = 0.8700001!
        Me.Label4.Width = 0.5!
        '
        'Label
        '
        Me.Label.DataField = "CliNombre"
        Me.Label.Height = 0.15!
        Me.Label.HyperLink = Nothing
        Me.Label.Left = 1.48!
        Me.Label.Name = "Label"
        Me.Label.Style = "font-size: 9pt"
        Me.Label.Text = "Label"
        Me.Label.Top = 1.183!
        Me.Label.Width = 4.0!
        '
        'Label1
        '
        Me.Label1.DataField = "Direccion"
        Me.Label1.Height = 0.1875!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 1.572!
        Me.Label1.Name = "Label1"
        Me.Label1.Style = "font-size: 9pt"
        Me.Label1.Text = "Label1"
        Me.Label1.Top = 1.463!
        Me.Label1.Width = 4.4375!
        '
        'Label5
        '
        Me.Label5.DataField = "CodigoCliente"
        Me.Label5.Height = 0.15!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 6.624001!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "font-size: 9pt"
        Me.Label5.Text = "Label5"
        Me.Label5.Top = 1.215!
        Me.Label5.Width = 1.0!
        '
        'Label6
        '
        Me.Label6.DataField = "DiasCredito"
        Me.Label6.Height = 0.15!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 4.745!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "font-size: 9pt"
        Me.Label6.Text = "Label6"
        Me.Label6.Top = 1.785!
        Me.Label6.Width = 0.5!
        '
        'Label7
        '
        Me.Label7.DataField = "FechaVencimientoFactura"
        Me.Label7.Height = 0.15!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 6.874001!
        Me.Label7.Name = "Label7"
        Me.Label7.Style = "font-size: 9pt"
        Me.Label7.Text = "Label7"
        Me.Label7.Top = 1.703!
        Me.Label7.Width = 1.0!
        '
        'Label8
        '
        Me.Label8.DataField = "NombreVendedor"
        Me.Label8.Height = 0.15!
        Me.Label8.HyperLink = Nothing
        Me.Label8.Left = 1.562!
        Me.Label8.Name = "Label8"
        Me.Label8.Style = "font-size: 9pt"
        Me.Label8.Text = "Label8"
        Me.Label8.Top = 1.933!
        Me.Label8.Width = 4.0!
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label191, Me.Label192, Me.Label193, Me.Label194, Me.Label197, Me.Label198, Me.Label199, Me.Label200})
        Me.PageFooter.Height = 1.166666!
        Me.PageFooter.Name = "PageFooter"
        '
        'actrptFactCreditoNvo
        '
        Me.MasterReport = False
        Me.PageSettings.Margins.Bottom = 0.2!
        Me.PageSettings.Margins.Left = 0!
        Me.PageSettings.Margins.Right = 0.5!
        Me.PageSettings.Margins.Top = 0.9!
        Me.PageSettings.PaperHeight = 11.0!
        Me.PageSettings.PaperWidth = 8.5!
        Me.PrintWidth = 7.958333!
        Me.Sections.Add(Me.PageHeader)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.PageFooter)
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule(resources.GetString("$this.StyleSheet"), "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" &
            "ld; font-size: 16pt; font-size-adjust: inherit; font-stretch: inherit", "Heading1", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: Times New Roman; font-style: italic; font-variant: inherit; font-wei" &
            "ght: bold; font-size: 14pt; font-size-adjust: inherit; font-stretch: inherit", "Heading2", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" &
            "ld; font-size: 13pt; font-size-adjust: inherit; font-stretch: inherit", "Heading3", "Normal"))
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label191, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label192, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label193, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label194, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label197, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label198, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label199, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label200, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label196, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

#End Region
    Public lblCollection As New Collection

    Private Sub actrptFactCreditoNvo_ReportStart(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart

        'Dim intLblIncr As Integer

        'lblCollection.Add(Label9)
        'lblCollection.Add(Label10)
        'lblCollection.Add(Label11)
        'lblCollection.Add(Label12)
        'lblCollection.Add(Label15)
        'lblCollection.Add(Label13)
        'lblCollection.Add(Label14)

        'lblCollection.Add(Label15)

        'Label2.Text = intDiaFact
        'Label3.Text = strMesFact
        'Label4.Text = lngYearFact
        'Label.Text = UCase(strClienteFact)
        'Label5.Text = UCase(strCodCliFact)
        'Label1.Text = UCase(strDirecFact)
        'Label6.Text = strDiasFact
        'Label7.Text = strFecVencFact
        'Label8.Text = UCase(strVendedor)
        'Label191.Text = Format(dblSubtotal, "#,##0.#0")
        'Label192.Text = Format(dblImpuesto, "#,##0.#0")
        'Label193.Text = Format(dblTotal, "#,##0.#0")
        'Label194.Text = Label194.Text.Trim() & " US$ " & CStr(Format((ConvierteADouble(dblTotal) / ConvierteADouble(dblTipoCambio)), "#,##0.#0"))
        'Label196.Text = strNumeroFact
        'Label197.Text = strValorFactCOR
        'intLblIncr = 0
        'For intIncr = 0 To 25
        '    If arrCredito(intIncr, 0) = "" Then
        '        Exit For
        '    End If
        '    For intIncr2 = 0 To 6
        '        intLblIncr = intLblIncr + 1
        '        lblCollection(intLblIncr).text = arrCredito(intIncr, intIncr2)
        '        If intIncr2 = 5 Then
        '            If lblCollection(intLblIncr).text = "Si" Then
        '                lblCollection(intLblIncr).text = "*"
        '            End If
        '        End If
        '    Next intIncr2
        'Next intIncr
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PageSettings.PaperHeight = 7.5F
        Me.PageSettings.PaperWidth = 8.5F
        Me.Document.Printer.PrinterName = ""

    End Sub
    Private Sub Detail_Format(ByVal sender As Object, ByVal e As System.EventArgs) Handles Detail.Format

        Try
            Label191.Text = Format(Label191.Value, "#,##0.#0")
            Label192.Text = Format(Label192.Value, "#,##0.#0")
            Label193.Text = Format(Label193.Value, "#,##0.#0")
            Label14.Text = Format(Label14.Value, "#,##0.#0")
            Label13.Text = Format(Label13.Value, "#,##0.#0")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "actrptRecibosCajaNvo"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            Exit Sub
        End Try

    End Sub
    Private Sub actrptFactCreditoNvo_ReportEnd(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportEnd

        'Dim pdf As New DataDynamics.ActiveReports.Export.Pdf.PdfExport

        'pdf.Export(Me.Document, "c:\facturas_actuales.pdf")
        Me.Document.Print(True, False)

    End Sub

End Class