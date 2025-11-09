Imports System
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document

Public Class actrptVtasUsuario
    Inherits DataDynamics.ActiveReports.ActiveReport
    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub
#Region "ActiveReports Designer generated code"
    Private WithEvents ReportHeader As DataDynamics.ActiveReports.ReportHeader = Nothing
    Private WithEvents PageHeader As DataDynamics.ActiveReports.PageHeader = Nothing
    Private WithEvents GroupHeader1 As DataDynamics.ActiveReports.GroupHeader = Nothing
    Private WithEvents GroupHeader3 As DataDynamics.ActiveReports.GroupHeader = Nothing
    Private WithEvents Detail As DataDynamics.ActiveReports.Detail = Nothing
    Private WithEvents GroupFooter3 As DataDynamics.ActiveReports.GroupFooter = Nothing
    Private WithEvents GroupFooter1 As DataDynamics.ActiveReports.GroupFooter = Nothing
    Private WithEvents PageFooter As DataDynamics.ActiveReports.PageFooter = Nothing
    Private WithEvents ReportFooter As DataDynamics.ActiveReports.ReportFooter = Nothing
    Private Label21 As DataDynamics.ActiveReports.Label = Nothing
    Private Label11 As DataDynamics.ActiveReports.Label = Nothing
    Private Label12 As DataDynamics.ActiveReports.Label = Nothing
    Private TextBox19 As DataDynamics.ActiveReports.TextBox = Nothing
    Private TextBox20 As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label14 As DataDynamics.ActiveReports.Label = Nothing
    Private Label15 As DataDynamics.ActiveReports.Label = Nothing
    Private Label16 As DataDynamics.ActiveReports.Label = Nothing
    Private Label17 As DataDynamics.ActiveReports.Label = Nothing
    Private Label18 As DataDynamics.ActiveReports.Label = Nothing
    Private Label19 As DataDynamics.ActiveReports.Label = Nothing
    Private Label8 As DataDynamics.ActiveReports.Label = Nothing
    Private txtCodigoAngecia As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label As DataDynamics.ActiveReports.Label = Nothing
    Private txtDesAgencia As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtCodigoVendedor As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label6 As DataDynamics.ActiveReports.Label = Nothing
    Private txtNumeroFactura As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtNombreFactura As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtFechaFactura As DataDynamics.ActiveReports.TextBox = Nothing
    Private TextBox7 As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtMontoCompra As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtMontoGanancia As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label7 As DataDynamics.ActiveReports.Label = Nothing
    Private txtTotAgenMontoVenta As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotAgenMontoCompra As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotAgenMontoGanancia As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label3 As DataDynamics.ActiveReports.Label = Nothing
    Private txtTotTpFaMontoVenta As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotTpFaMontoCompra As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotTpFactMontoGanancia As DataDynamics.ActiveReports.TextBox = Nothing
    Private Label5 As DataDynamics.ActiveReports.Label = Nothing
    Private txtTotalVenta As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotalCompra As DataDynamics.ActiveReports.TextBox = Nothing
    Private txtTotalGanancia As DataDynamics.ActiveReports.TextBox = Nothing
    Private WithEvents Label4 As DataDynamics.ActiveReports.Label
    Private WithEvents lblTipoFactura As DataDynamics.ActiveReports.Label
    Friend WithEvents txtTipoFactura As DataDynamics.ActiveReports.TextBox
    Friend WithEvents GroupHeader2 As DataDynamics.ActiveReports.GroupHeader
    Friend WithEvents GroupFooter2 As DataDynamics.ActiveReports.GroupFooter
    Private WithEvents Label1 As DataDynamics.ActiveReports.Label
    Private WithEvents txtTotVendMontoVenta As DataDynamics.ActiveReports.TextBox
    Private WithEvents txtTotVendMontoCompra As DataDynamics.ActiveReports.TextBox
    Private WithEvents txtTotVendlMontoGanancia As DataDynamics.ActiveReports.TextBox
    Friend WithEvents ReportInfo1 As DataDynamics.ActiveReports.ReportInfo
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(actrptVtasUsuario))
        Me.Detail = New DataDynamics.ActiveReports.Detail()
        Me.txtNumeroFactura = New DataDynamics.ActiveReports.TextBox()
        Me.txtNombreFactura = New DataDynamics.ActiveReports.TextBox()
        Me.txtFechaFactura = New DataDynamics.ActiveReports.TextBox()
        Me.TextBox7 = New DataDynamics.ActiveReports.TextBox()
        Me.txtMontoCompra = New DataDynamics.ActiveReports.TextBox()
        Me.txtMontoGanancia = New DataDynamics.ActiveReports.TextBox()
        Me.ReportHeader = New DataDynamics.ActiveReports.ReportHeader()
        Me.ReportFooter = New DataDynamics.ActiveReports.ReportFooter()
        Me.Label5 = New DataDynamics.ActiveReports.Label()
        Me.txtTotalVenta = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotalCompra = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotalGanancia = New DataDynamics.ActiveReports.TextBox()
        Me.PageHeader = New DataDynamics.ActiveReports.PageHeader()
        Me.Label21 = New DataDynamics.ActiveReports.Label()
        Me.Label11 = New DataDynamics.ActiveReports.Label()
        Me.Label12 = New DataDynamics.ActiveReports.Label()
        Me.TextBox19 = New DataDynamics.ActiveReports.TextBox()
        Me.TextBox20 = New DataDynamics.ActiveReports.TextBox()
        Me.Label14 = New DataDynamics.ActiveReports.Label()
        Me.Label15 = New DataDynamics.ActiveReports.Label()
        Me.Label16 = New DataDynamics.ActiveReports.Label()
        Me.Label17 = New DataDynamics.ActiveReports.Label()
        Me.Label18 = New DataDynamics.ActiveReports.Label()
        Me.Label19 = New DataDynamics.ActiveReports.Label()
        Me.Label4 = New DataDynamics.ActiveReports.Label()
        Me.Label8 = New DataDynamics.ActiveReports.Label()
        Me.PageFooter = New DataDynamics.ActiveReports.PageFooter()
        Me.ReportInfo1 = New DataDynamics.ActiveReports.ReportInfo()
        Me.GroupHeader1 = New DataDynamics.ActiveReports.GroupHeader()
        Me.txtCodigoVendedor = New DataDynamics.ActiveReports.TextBox()
        Me.Label6 = New DataDynamics.ActiveReports.Label()
        Me.lblTipoFactura = New DataDynamics.ActiveReports.Label()
        Me.txtTipoFactura = New DataDynamics.ActiveReports.TextBox()
        Me.txtCodigoAngecia = New DataDynamics.ActiveReports.TextBox()
        Me.Label = New DataDynamics.ActiveReports.Label()
        Me.txtDesAgencia = New DataDynamics.ActiveReports.TextBox()
        Me.GroupFooter1 = New DataDynamics.ActiveReports.GroupFooter()
        Me.txtTotTpFaMontoVenta = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotTpFaMontoCompra = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotTpFactMontoGanancia = New DataDynamics.ActiveReports.TextBox()
        Me.Label1 = New DataDynamics.ActiveReports.Label()
        Me.TextBox1 = New DataDynamics.ActiveReports.TextBox()
        Me.Label3 = New DataDynamics.ActiveReports.Label()
        Me.TextBox3 = New DataDynamics.ActiveReports.TextBox()
        Me.GroupHeader3 = New DataDynamics.ActiveReports.GroupHeader()
        Me.GroupFooter3 = New DataDynamics.ActiveReports.GroupFooter()
        Me.Label7 = New DataDynamics.ActiveReports.Label()
        Me.txtTotAgenMontoVenta = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotAgenMontoCompra = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotAgenMontoGanancia = New DataDynamics.ActiveReports.TextBox()
        Me.TextBox2 = New DataDynamics.ActiveReports.TextBox()
        Me.GroupHeader2 = New DataDynamics.ActiveReports.GroupHeader()
        Me.GroupFooter2 = New DataDynamics.ActiveReports.GroupFooter()
        Me.txtTotVendMontoVenta = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotVendMontoCompra = New DataDynamics.ActiveReports.TextBox()
        Me.txtTotVendlMontoGanancia = New DataDynamics.ActiveReports.TextBox()
        CType(Me.txtNumeroFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNombreFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMontoCompra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMontoGanancia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotalVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotalCompra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotalGanancia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox20, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReportInfo1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCodigoVendedor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblTipoFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTipoFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCodigoAngecia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDesAgencia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotTpFaMontoVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotTpFaMontoCompra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotTpFactMontoGanancia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotAgenMontoVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotAgenMontoCompra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotAgenMontoGanancia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotVendMontoVenta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotVendMontoCompra, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTotVendlMontoGanancia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.ColumnSpacing = 0!
        Me.Detail.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.txtNumeroFactura, Me.txtNombreFactura, Me.txtFechaFactura, Me.TextBox7, Me.txtMontoCompra, Me.txtMontoGanancia})
        Me.Detail.Height = 0.1979167!
        Me.Detail.Name = "Detail"
        '
        'txtNumeroFactura
        '
        Me.txtNumeroFactura.DataField = "NumeroFactura"
        Me.txtNumeroFactura.Height = 0.1875!
        Me.txtNumeroFactura.Left = 0.05!
        Me.txtNumeroFactura.Name = "txtNumeroFactura"
        Me.txtNumeroFactura.Style = "font-weight: normal; font-size: 8.25pt; font-family: Times New Roman"
        Me.txtNumeroFactura.Text = Nothing
        Me.txtNumeroFactura.Top = 0!
        Me.txtNumeroFactura.Width = 0.6000001!
        '
        'txtNombreFactura
        '
        Me.txtNombreFactura.DataField = "NombreFactura"
        Me.txtNombreFactura.Height = 0.1875!
        Me.txtNombreFactura.Left = 0.6875!
        Me.txtNombreFactura.Name = "txtNombreFactura"
        Me.txtNombreFactura.Style = "font-weight: normal; font-size: 8.25pt; font-family: Times New Roman"
        Me.txtNombreFactura.Text = Nothing
        Me.txtNombreFactura.Top = 0!
        Me.txtNombreFactura.Width = 2.5!
        '
        'txtFechaFactura
        '
        Me.txtFechaFactura.DataField = "FechaFactura"
        Me.txtFechaFactura.Height = 0.1875!
        Me.txtFechaFactura.Left = 4.1!
        Me.txtFechaFactura.Name = "txtFechaFactura"
        Me.txtFechaFactura.OutputFormat = resources.GetString("txtFechaFactura.OutputFormat")
        Me.txtFechaFactura.Style = "text-align: right; font-weight: normal; font-size: 8.25pt; font-family: Times New" &
    " Roman"
        Me.txtFechaFactura.Text = Nothing
        Me.txtFechaFactura.Top = 0!
        Me.txtFechaFactura.Width = 0.75!
        '
        'TextBox7
        '
        Me.TextBox7.DataField = "SubTotal"
        Me.TextBox7.Height = 0.1875!
        Me.TextBox7.Left = 5.0475!
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.OutputFormat = resources.GetString("TextBox7.OutputFormat")
        Me.TextBox7.Style = "text-align: right; font-weight: normal; font-size: 8.25pt; font-family: Times New" &
    " Roman"
        Me.TextBox7.Text = Nothing
        Me.TextBox7.Top = 0!
        Me.TextBox7.Width = 0.6875!
        '
        'txtMontoCompra
        '
        Me.txtMontoCompra.DataField = "SubTotalCosto"
        Me.txtMontoCompra.Height = 0.1875!
        Me.txtMontoCompra.Left = 5.89!
        Me.txtMontoCompra.Name = "txtMontoCompra"
        Me.txtMontoCompra.OutputFormat = resources.GetString("txtMontoCompra.OutputFormat")
        Me.txtMontoCompra.Style = "text-align: right; font-weight: normal; font-size: 8.25pt; font-family: Times New" &
    " Roman"
        Me.txtMontoCompra.Text = Nothing
        Me.txtMontoCompra.Top = 0.00000005960464!
        Me.txtMontoCompra.Width = 0.6624999!
        '
        'txtMontoGanancia
        '
        Me.txtMontoGanancia.DataField = "Ganancia"
        Me.txtMontoGanancia.Height = 0.1875!
        Me.txtMontoGanancia.Left = 6.66!
        Me.txtMontoGanancia.Name = "txtMontoGanancia"
        Me.txtMontoGanancia.OutputFormat = resources.GetString("txtMontoGanancia.OutputFormat")
        Me.txtMontoGanancia.Style = "text-align: right; font-weight: normal; font-size: 8.25pt; font-family: Times New" &
    " Roman"
        Me.txtMontoGanancia.Text = Nothing
        Me.txtMontoGanancia.Top = 0!
        Me.txtMontoGanancia.Width = 0.75!
        '
        'ReportHeader
        '
        Me.ReportHeader.Height = 0!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label5, Me.txtTotalVenta, Me.txtTotalCompra, Me.txtTotalGanancia})
        Me.ReportFooter.Height = 0.3125!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'Label5
        '
        Me.Label5.Height = 0.1875!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 0!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "text-align: right; font-weight: bold; font-size: 9pt"
        Me.Label5.Text = "Total del Reporte"
        Me.Label5.Top = 0!
        Me.Label5.Width = 1.2375!
        '
        'txtTotalVenta
        '
        Me.txtTotalVenta.DataField = "SubTotal"
        Me.txtTotalVenta.Height = 0.1875!
        Me.txtTotalVenta.Left = 5.0475!
        Me.txtTotalVenta.Name = "txtTotalVenta"
        Me.txtTotalVenta.OutputFormat = resources.GetString("txtTotalVenta.OutputFormat")
        Me.txtTotalVenta.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotalVenta.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.All
        Me.txtTotalVenta.SummaryType = DataDynamics.ActiveReports.SummaryType.GrandTotal
        Me.txtTotalVenta.Text = Nothing
        Me.txtTotalVenta.Top = 0!
        Me.txtTotalVenta.Width = 0.6875!
        '
        'txtTotalCompra
        '
        Me.txtTotalCompra.DataField = "SubTotalCosto"
        Me.txtTotalCompra.Height = 0.1875!
        Me.txtTotalCompra.Left = 5.89!
        Me.txtTotalCompra.Name = "txtTotalCompra"
        Me.txtTotalCompra.OutputFormat = resources.GetString("txtTotalCompra.OutputFormat")
        Me.txtTotalCompra.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotalCompra.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.All
        Me.txtTotalCompra.SummaryType = DataDynamics.ActiveReports.SummaryType.GrandTotal
        Me.txtTotalCompra.Text = Nothing
        Me.txtTotalCompra.Top = 0!
        Me.txtTotalCompra.Width = 0.6875!
        '
        'txtTotalGanancia
        '
        Me.txtTotalGanancia.DataField = "Ganancia"
        Me.txtTotalGanancia.Height = 0.1875!
        Me.txtTotalGanancia.Left = 6.725!
        Me.txtTotalGanancia.Name = "txtTotalGanancia"
        Me.txtTotalGanancia.OutputFormat = resources.GetString("txtTotalGanancia.OutputFormat")
        Me.txtTotalGanancia.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotalGanancia.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.All
        Me.txtTotalGanancia.SummaryType = DataDynamics.ActiveReports.SummaryType.GrandTotal
        Me.txtTotalGanancia.Text = Nothing
        Me.txtTotalGanancia.Top = 0.00000005960464!
        Me.txtTotalGanancia.Width = 0.6875!
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label21, Me.Label11, Me.Label12, Me.TextBox19, Me.TextBox20, Me.Label14, Me.Label15, Me.Label16, Me.Label17, Me.Label18, Me.Label19, Me.Label4, Me.Label8})
        Me.PageHeader.Height = 1.21875!
        Me.PageHeader.Name = "PageHeader"
        '
        'Label21
        '
        Me.Label21.Height = 0.2!
        Me.Label21.HyperLink = Nothing
        Me.Label21.Left = 0.0625!
        Me.Label21.Name = "Label21"
        Me.Label21.Style = "font-weight: bold; font-size: 9.75pt"
        Me.Label21.Text = "REPORTE DE COMISIONES POR  VENDEDOR"
        Me.Label21.Top = 0.25!
        Me.Label21.Width = 3.2!
        '
        'Label11
        '
        Me.Label11.Height = 0.2!
        Me.Label11.HyperLink = Nothing
        Me.Label11.Left = 4.98!
        Me.Label11.Name = "Label11"
        Me.Label11.Style = "font-weight: bold; font-size: 9.75pt"
        Me.Label11.Text = "Fecha de Impresión"
        Me.Label11.Top = 0.05!
        Me.Label11.Width = 1.35!
        '
        'Label12
        '
        Me.Label12.Height = 0.2!
        Me.Label12.HyperLink = Nothing
        Me.Label12.Left = 4.98!
        Me.Label12.Name = "Label12"
        Me.Label12.Style = "font-weight: bold; font-size: 9.75pt"
        Me.Label12.Text = "Hora de Impresión"
        Me.Label12.Top = 0.25!
        Me.Label12.Width = 1.35!
        '
        'TextBox19
        '
        Me.TextBox19.Height = 0.2!
        Me.TextBox19.Left = 6.39!
        Me.TextBox19.Name = "TextBox19"
        Me.TextBox19.Style = "text-align: right"
        Me.TextBox19.Text = "TextBox19"
        Me.TextBox19.Top = 0.05!
        Me.TextBox19.Width = 0.9999999!
        '
        'TextBox20
        '
        Me.TextBox20.Height = 0.2!
        Me.TextBox20.Left = 6.39!
        Me.TextBox20.Name = "TextBox20"
        Me.TextBox20.Style = "text-align: right"
        Me.TextBox20.Text = "TextBox20"
        Me.TextBox20.Top = 0.25!
        Me.TextBox20.Width = 0.9999999!
        '
        'Label14
        '
        Me.Label14.Height = 0.1875!
        Me.Label14.HyperLink = Nothing
        Me.Label14.Left = 0!
        Me.Label14.Name = "Label14"
        Me.Label14.Style = "font-weight: bold; font-size: 8.25pt"
        Me.Label14.Text = "Factura"
        Me.Label14.Top = 1.0!
        Me.Label14.Width = 0.55!
        '
        'Label15
        '
        Me.Label15.Height = 0.1875!
        Me.Label15.HyperLink = Nothing
        Me.Label15.Left = 0.6499999!
        Me.Label15.Name = "Label15"
        Me.Label15.Style = "font-weight: bold; font-size: 8.25pt"
        Me.Label15.Text = "Nombre Factura"
        Me.Label15.Top = 1.0!
        Me.Label15.Width = 1.45!
        '
        'Label16
        '
        Me.Label16.Height = 0.1875!
        Me.Label16.HyperLink = Nothing
        Me.Label16.Left = 4.1!
        Me.Label16.Name = "Label16"
        Me.Label16.Style = "font-weight: bold; font-size: 8.25pt"
        Me.Label16.Text = "Fecha Factura"
        Me.Label16.Top = 1.0!
        Me.Label16.Width = 0.8125!
        '
        'Label17
        '
        Me.Label17.Height = 0.1875!
        Me.Label17.HyperLink = Nothing
        Me.Label17.Left = 4.985!
        Me.Label17.Name = "Label17"
        Me.Label17.Style = "text-align: center; font-weight: bold; font-size: 8.25pt"
        Me.Label17.Text = "Monto Venta"
        Me.Label17.Top = 1.0!
        Me.Label17.Width = 0.8125!
        '
        'Label18
        '
        Me.Label18.Height = 0.3125!
        Me.Label18.HyperLink = Nothing
        Me.Label18.Left = 5.89!
        Me.Label18.Name = "Label18"
        Me.Label18.Style = "text-align: center; font-weight: bold; font-size: 8.25pt"
        Me.Label18.Text = "Monto Costo"
        Me.Label18.Top = 0.8750001!
        Me.Label18.Width = 0.625!
        '
        'Label19
        '
        Me.Label19.Height = 0.3125!
        Me.Label19.HyperLink = Nothing
        Me.Label19.Left = 6.6!
        Me.Label19.Name = "Label19"
        Me.Label19.Style = "text-align: center; font-weight: bold; font-size: 8.25pt"
        Me.Label19.Text = "Monto Ganancia"
        Me.Label19.Top = 0.8750001!
        Me.Label19.Width = 0.625!
        '
        'Label4
        '
        Me.Label4.Height = 0.2!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 0.075!
        Me.Label4.Name = "Label4"
        Me.Label4.Style = "font-weight: bold; font-size: 9.75pt"
        Me.Label4.Text = ""
        Me.Label4.Top = 0.45!
        Me.Label4.Width = 2.75!
        '
        'Label8
        '
        Me.Label8.Height = 0.2!
        Me.Label8.HyperLink = Nothing
        Me.Label8.Left = 0.0625!
        Me.Label8.Name = "Label8"
        Me.Label8.Style = "font-weight: bold; font-size: 9.75pt"
        Me.Label8.Text = "REPORTE GENERADO DE LA FACTURACION"
        Me.Label8.Top = 0.0625!
        Me.Label8.Width = 3.0!
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.ReportInfo1})
        Me.PageFooter.Height = 0.46875!
        Me.PageFooter.Name = "PageFooter"
        '
        'ReportInfo1
        '
        Me.ReportInfo1.FormatString = "Página {PageNumber} de {PageCount}"
        Me.ReportInfo1.Height = 0.1875!
        Me.ReportInfo1.Left = 6.0!
        Me.ReportInfo1.Name = "ReportInfo1"
        Me.ReportInfo1.Style = "ddo-char-set: 1; font-weight: bold"
        Me.ReportInfo1.Top = 0.0625!
        Me.ReportInfo1.Width = 1.3125!
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.txtDesAgencia, Me.txtCodigoAngecia, Me.Label})
        Me.GroupHeader1.DataField = "Agencia"
        Me.GroupHeader1.Height = 0.2388889!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'txtCodigoVendedor
        '
        Me.txtCodigoVendedor.DataField = "NombreUsuario"
        Me.txtCodigoVendedor.Height = 0.1875!
        Me.txtCodigoVendedor.Left = 0.761!
        Me.txtCodigoVendedor.Name = "txtCodigoVendedor"
        Me.txtCodigoVendedor.Style = "font-weight: bold; font-size: 9pt"
        Me.txtCodigoVendedor.Text = Nothing
        Me.txtCodigoVendedor.Top = 0!
        Me.txtCodigoVendedor.Width = 3.4725!
        '
        'Label6
        '
        Me.Label6.Height = 0.1875!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 0.05000003!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "font-weight: bold; font-size: 9pt"
        Me.Label6.Text = "USUARIO:"
        Me.Label6.Top = 0!
        Me.Label6.Width = 0.67!
        '
        'lblTipoFactura
        '
        Me.lblTipoFactura.Height = 0.1875!
        Me.lblTipoFactura.HyperLink = Nothing
        Me.lblTipoFactura.Left = 0!
        Me.lblTipoFactura.Name = "lblTipoFactura"
        Me.lblTipoFactura.Style = "font-weight: bold; font-size: 9pt"
        Me.lblTipoFactura.Text = "TIPO FACTURA:"
        Me.lblTipoFactura.Top = 0!
        Me.lblTipoFactura.Width = 1.0!
        '
        'txtTipoFactura
        '
        Me.txtTipoFactura.DataField = "TipoFactura"
        Me.txtTipoFactura.Height = 0.1875!
        Me.txtTipoFactura.Left = 1.03!
        Me.txtTipoFactura.Name = "txtTipoFactura"
        Me.txtTipoFactura.Style = "font-weight: bold"
        Me.txtTipoFactura.Text = Nothing
        Me.txtTipoFactura.Top = 0!
        Me.txtTipoFactura.Width = 3.25!
        '
        'txtCodigoAngecia
        '
        Me.txtCodigoAngecia.DataField = "codigosuc"
        Me.txtCodigoAngecia.Height = 0.1875!
        Me.txtCodigoAngecia.Left = 3.792932!
        Me.txtCodigoAngecia.Name = "txtCodigoAngecia"
        Me.txtCodigoAngecia.Style = "font-weight: bold; font-size: 9pt"
        Me.txtCodigoAngecia.Text = Nothing
        Me.txtCodigoAngecia.Top = 0!
        Me.txtCodigoAngecia.Width = 0.375!
        '
        'Label
        '
        Me.Label.Height = 0.1875!
        Me.Label.HyperLink = Nothing
        Me.Label.Left = 0.04300737!
        Me.Label.Name = "Label"
        Me.Label.Style = "font-weight: bold; font-size: 9pt"
        Me.Label.Text = "AGENCIA:"
        Me.Label.Top = 0!
        Me.Label.Width = 0.647!
        '
        'txtDesAgencia
        '
        Me.txtDesAgencia.DataField = "Agencia"
        Me.txtDesAgencia.Height = 0.1875!
        Me.txtDesAgencia.Left = 0.761!
        Me.txtDesAgencia.Name = "txtDesAgencia"
        Me.txtDesAgencia.Style = "font-weight: bold; font-size: 9pt"
        Me.txtDesAgencia.Text = Nothing
        Me.txtDesAgencia.Top = 0!
        Me.txtDesAgencia.Width = 2.9375!
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.TextBox2, Me.Label7, Me.txtTotAgenMontoVenta, Me.txtTotAgenMontoCompra, Me.txtTotAgenMontoGanancia})
        Me.GroupFooter1.Height = 0.3125!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'txtTotTpFaMontoVenta
        '
        Me.txtTotTpFaMontoVenta.DataField = "SubTotal"
        Me.txtTotTpFaMontoVenta.Height = 0.1875!
        Me.txtTotTpFaMontoVenta.Left = 5.0475!
        Me.txtTotTpFaMontoVenta.Name = "txtTotTpFaMontoVenta"
        Me.txtTotTpFaMontoVenta.OutputFormat = resources.GetString("txtTotTpFaMontoVenta.OutputFormat")
        Me.txtTotTpFaMontoVenta.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotTpFaMontoVenta.SummaryGroup = "GroupHeader3"
        Me.txtTotTpFaMontoVenta.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotTpFaMontoVenta.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotTpFaMontoVenta.Text = Nothing
        Me.txtTotTpFaMontoVenta.Top = 0!
        Me.txtTotTpFaMontoVenta.Width = 0.6875!
        '
        'txtTotTpFaMontoCompra
        '
        Me.txtTotTpFaMontoCompra.DataField = "SubTotalCosto"
        Me.txtTotTpFaMontoCompra.Height = 0.1875!
        Me.txtTotTpFaMontoCompra.Left = 5.89!
        Me.txtTotTpFaMontoCompra.Name = "txtTotTpFaMontoCompra"
        Me.txtTotTpFaMontoCompra.OutputFormat = resources.GetString("txtTotTpFaMontoCompra.OutputFormat")
        Me.txtTotTpFaMontoCompra.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotTpFaMontoCompra.SummaryGroup = "GroupHeader3"
        Me.txtTotTpFaMontoCompra.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotTpFaMontoCompra.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotTpFaMontoCompra.Text = Nothing
        Me.txtTotTpFaMontoCompra.Top = 0.00000005960464!
        Me.txtTotTpFaMontoCompra.Width = 0.6875!
        '
        'txtTotTpFactMontoGanancia
        '
        Me.txtTotTpFactMontoGanancia.DataField = "Ganancia"
        Me.txtTotTpFactMontoGanancia.Height = 0.1875!
        Me.txtTotTpFactMontoGanancia.Left = 6.66!
        Me.txtTotTpFactMontoGanancia.Name = "txtTotTpFactMontoGanancia"
        Me.txtTotTpFactMontoGanancia.OutputFormat = resources.GetString("txtTotTpFactMontoGanancia.OutputFormat")
        Me.txtTotTpFactMontoGanancia.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotTpFactMontoGanancia.SummaryGroup = "GroupHeader3"
        Me.txtTotTpFactMontoGanancia.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotTpFactMontoGanancia.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotTpFactMontoGanancia.Text = Nothing
        Me.txtTotTpFactMontoGanancia.Top = 0!
        Me.txtTotTpFactMontoGanancia.Width = 0.75!
        '
        'Label1
        '
        Me.Label1.Height = 0.1875!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 0.761417!
        Me.Label1.Name = "Label1"
        Me.Label1.Style = "text-align: right; font-weight: bold; font-size: 9pt"
        Me.Label1.Text = "Total del Usuario:"
        Me.Label1.Top = 0!
        Me.Label1.Width = 1.195!
        '
        'TextBox1
        '
        Me.TextBox1.DataField = "NombreUsuario"
        Me.TextBox1.Height = 0.1875!
        Me.TextBox1.Left = 2.027!
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Style = "font-weight: bold; font-size: 9pt"
        Me.TextBox1.Text = Nothing
        Me.TextBox1.Top = 0!
        Me.TextBox1.Width = 2.9375!
        '
        'Label3
        '
        Me.Label3.Height = 0.1875!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 0.19!
        Me.Label3.Name = "Label3"
        Me.Label3.Style = "text-align: right; font-weight: bold; font-size: 9pt"
        Me.Label3.Text = "Total de Tipo Factura:"
        Me.Label3.Top = 0!
        Me.Label3.Width = 1.779417!
        '
        'TextBox3
        '
        Me.TextBox3.DataField = "TipoFactura"
        Me.TextBox3.Height = 0.1875!
        Me.TextBox3.Left = 2.027!
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Style = "font-weight: bold"
        Me.TextBox3.Text = Nothing
        Me.TextBox3.Top = 0!
        Me.TextBox3.Width = 2.9375!
        '
        'GroupHeader3
        '
        Me.GroupHeader3.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.txtCodigoVendedor, Me.Label6})
        Me.GroupHeader3.DataField = "NombreUsuario"
        Me.GroupHeader3.Height = 0.25!
        Me.GroupHeader3.Name = "GroupHeader3"
        '
        'GroupFooter3
        '
        Me.GroupFooter3.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.TextBox1, Me.txtTotTpFaMontoVenta, Me.txtTotTpFaMontoCompra, Me.txtTotTpFactMontoGanancia, Me.Label1})
        Me.GroupFooter3.Height = 0.25!
        Me.GroupFooter3.Name = "GroupFooter3"
        '
        'Label7
        '
        Me.Label7.Height = 0.1875!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 0.7814171!
        Me.Label7.Name = "Label7"
        Me.Label7.Style = "text-align: right; font-weight: bold; font-size: 9pt"
        Me.Label7.Text = "Total de Agencia:"
        Me.Label7.Top = 0!
        Me.Label7.Width = 1.175!
        '
        'txtTotAgenMontoVenta
        '
        Me.txtTotAgenMontoVenta.DataField = "SubTotal"
        Me.txtTotAgenMontoVenta.Height = 0.1875!
        Me.txtTotAgenMontoVenta.Left = 5.0475!
        Me.txtTotAgenMontoVenta.Name = "txtTotAgenMontoVenta"
        Me.txtTotAgenMontoVenta.OutputFormat = resources.GetString("txtTotAgenMontoVenta.OutputFormat")
        Me.txtTotAgenMontoVenta.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotAgenMontoVenta.SummaryGroup = "GroupHeader1"
        Me.txtTotAgenMontoVenta.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotAgenMontoVenta.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotAgenMontoVenta.Text = Nothing
        Me.txtTotAgenMontoVenta.Top = 0!
        Me.txtTotAgenMontoVenta.Width = 0.6875!
        '
        'txtTotAgenMontoCompra
        '
        Me.txtTotAgenMontoCompra.DataField = "SubTotalCosto"
        Me.txtTotAgenMontoCompra.Height = 0.1875!
        Me.txtTotAgenMontoCompra.Left = 5.89!
        Me.txtTotAgenMontoCompra.Name = "txtTotAgenMontoCompra"
        Me.txtTotAgenMontoCompra.OutputFormat = resources.GetString("txtTotAgenMontoCompra.OutputFormat")
        Me.txtTotAgenMontoCompra.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotAgenMontoCompra.SummaryGroup = "GroupHeader1"
        Me.txtTotAgenMontoCompra.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotAgenMontoCompra.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotAgenMontoCompra.Text = Nothing
        Me.txtTotAgenMontoCompra.Top = 0.00000005960464!
        Me.txtTotAgenMontoCompra.Width = 0.6624999!
        '
        'txtTotAgenMontoGanancia
        '
        Me.txtTotAgenMontoGanancia.DataField = "Ganancia"
        Me.txtTotAgenMontoGanancia.Height = 0.1875!
        Me.txtTotAgenMontoGanancia.Left = 6.66!
        Me.txtTotAgenMontoGanancia.Name = "txtTotAgenMontoGanancia"
        Me.txtTotAgenMontoGanancia.OutputFormat = resources.GetString("txtTotAgenMontoGanancia.OutputFormat")
        Me.txtTotAgenMontoGanancia.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotAgenMontoGanancia.SummaryGroup = "GroupHeader1"
        Me.txtTotAgenMontoGanancia.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotAgenMontoGanancia.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotAgenMontoGanancia.Text = Nothing
        Me.txtTotAgenMontoGanancia.Top = 0!
        Me.txtTotAgenMontoGanancia.Width = 0.75!
        '
        'TextBox2
        '
        Me.TextBox2.DataField = "Agencia"
        Me.TextBox2.Height = 0.1875!
        Me.TextBox2.Left = 2.027!
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Style = "font-weight: bold; font-size: 9pt"
        Me.TextBox2.Text = Nothing
        Me.TextBox2.Top = 0!
        Me.TextBox2.Width = 2.9375!
        '
        'GroupHeader2
        '
        Me.GroupHeader2.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.txtTipoFactura, Me.lblTipoFactura})
        Me.GroupHeader2.DataField = "TipoFactura"
        Me.GroupHeader2.Height = 0.25!
        Me.GroupHeader2.Name = "GroupHeader2"
        '
        'GroupFooter2
        '
        Me.GroupFooter2.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.txtTotVendMontoVenta, Me.txtTotVendMontoCompra, Me.txtTotVendlMontoGanancia, Me.Label3, Me.TextBox3})
        Me.GroupFooter2.Height = 0.25!
        Me.GroupFooter2.Name = "GroupFooter2"
        '
        'txtTotVendMontoVenta
        '
        Me.txtTotVendMontoVenta.DataField = "SubTotal"
        Me.txtTotVendMontoVenta.Height = 0.1875!
        Me.txtTotVendMontoVenta.Left = 5.0475!
        Me.txtTotVendMontoVenta.Name = "txtTotVendMontoVenta"
        Me.txtTotVendMontoVenta.OutputFormat = resources.GetString("txtTotVendMontoVenta.OutputFormat")
        Me.txtTotVendMontoVenta.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotVendMontoVenta.SummaryGroup = "GroupHeader2"
        Me.txtTotVendMontoVenta.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotVendMontoVenta.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotVendMontoVenta.Text = Nothing
        Me.txtTotVendMontoVenta.Top = 0!
        Me.txtTotVendMontoVenta.Width = 0.6875!
        '
        'txtTotVendMontoCompra
        '
        Me.txtTotVendMontoCompra.DataField = "SubTotalCosto"
        Me.txtTotVendMontoCompra.Height = 0.1875!
        Me.txtTotVendMontoCompra.Left = 5.89!
        Me.txtTotVendMontoCompra.Name = "txtTotVendMontoCompra"
        Me.txtTotVendMontoCompra.OutputFormat = resources.GetString("txtTotVendMontoCompra.OutputFormat")
        Me.txtTotVendMontoCompra.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotVendMontoCompra.SummaryGroup = "GroupHeader2"
        Me.txtTotVendMontoCompra.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotVendMontoCompra.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotVendMontoCompra.Text = Nothing
        Me.txtTotVendMontoCompra.Top = 0.00000005960464!
        Me.txtTotVendMontoCompra.Width = 0.6624999!
        '
        'txtTotVendlMontoGanancia
        '
        Me.txtTotVendlMontoGanancia.DataField = "Ganancia"
        Me.txtTotVendlMontoGanancia.Height = 0.1875!
        Me.txtTotVendlMontoGanancia.Left = 6.66!
        Me.txtTotVendlMontoGanancia.Name = "txtTotVendlMontoGanancia"
        Me.txtTotVendlMontoGanancia.OutputFormat = resources.GetString("txtTotVendlMontoGanancia.OutputFormat")
        Me.txtTotVendlMontoGanancia.Style = "text-align: right; font-weight: bold; font-size: 8.25pt; font-family: Times New R" &
    "oman"
        Me.txtTotVendlMontoGanancia.SummaryGroup = "GroupHeader2"
        Me.txtTotVendlMontoGanancia.SummaryRunning = DataDynamics.ActiveReports.SummaryRunning.Group
        Me.txtTotVendlMontoGanancia.SummaryType = DataDynamics.ActiveReports.SummaryType.SubTotal
        Me.txtTotVendlMontoGanancia.Text = Nothing
        Me.txtTotVendlMontoGanancia.Top = 0!
        Me.txtTotVendlMontoGanancia.Width = 0.75!
        '
        'actrptVtasUsuario
        '
        Me.MasterReport = False
        Me.PageSettings.Margins.Bottom = 0.2!
        Me.PageSettings.Margins.Left = 0.5!
        Me.PageSettings.Margins.Right = 0.5!
        Me.PageSettings.Margins.Top = 0.5!
        Me.PageSettings.PaperHeight = 11.0!
        Me.PageSettings.PaperWidth = 8.5!
        Me.PrintWidth = 7.8605!
        Me.Sections.Add(Me.ReportHeader)
        Me.Sections.Add(Me.PageHeader)
        Me.Sections.Add(Me.GroupHeader1)
        Me.Sections.Add(Me.GroupHeader3)
        Me.Sections.Add(Me.GroupHeader2)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.GroupFooter2)
        Me.Sections.Add(Me.GroupFooter3)
        Me.Sections.Add(Me.GroupFooter1)
        Me.Sections.Add(Me.PageFooter)
        Me.Sections.Add(Me.ReportFooter)
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule(resources.GetString("$this.StyleSheet"), "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" &
            "ld; font-size: 16pt; font-size-adjust: inherit; font-stretch: inherit", "Heading1", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: Times New Roman; font-style: italic; font-variant: inherit; font-wei" &
            "ght: bold; font-size: 14pt; font-size-adjust: inherit; font-stretch: inherit", "Heading2", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" &
            "ld; font-size: 13pt; font-size-adjust: inherit; font-stretch: inherit", "Heading3", "Normal"))
        CType(Me.txtNumeroFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNombreFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMontoCompra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMontoGanancia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotalVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotalCompra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotalGanancia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox20, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReportInfo1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCodigoVendedor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblTipoFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTipoFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCodigoAngecia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDesAgencia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotTpFaMontoVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotTpFaMontoCompra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotTpFactMontoGanancia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotAgenMontoVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotAgenMontoCompra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotAgenMontoGanancia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotVendMontoVenta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotVendMontoCompra, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTotVendlMontoGanancia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

#End Region

    Private Sub actrptVtasUsuario_ReportStart(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart

        TextBox19.Text = Format(Now, "dd-MMM-yyyy")
        TextBox20.Text = Format(Now, "hh:mm:ss tt")

        Me.Document.Printer.PrinterName = ""
    End Sub

    Private Sub GroupHeader1_Format(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupHeader1.Format

    End Sub
End Class
