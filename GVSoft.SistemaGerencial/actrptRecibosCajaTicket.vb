Imports System
Imports System.Collections.Generic
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.ReglaNegocio
Imports GVSoft.SistemaGerencial.Utilidades
Imports System.Data.Common

Public Class actrptRecibosCajaTicket
    Inherits DataDynamics.ActiveReports.ActiveReport
    Private Shared sSentenciaSql As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreMetodo As String = String.Empty
    Private drRecibos As IDataReader = Nothing
    Friend WithEvents Label127 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label136 As Label
    Friend WithEvents Label43 As Label
    Friend WithEvents Label137 As Label
    Friend WithEvents Label138 As Label
    Friend WithEvents Label44 As Label
    Friend WithEvents lblUsuario As Label
    Friend WithEvents lblImpresion As Label
    Friend WithEvents Label46 As Label
    Friend WithEvents Label126 As Label
    Friend WithEvents lblDia As Label
    Friend WithEvents lblMes As Label
    Friend WithEvents lblAnio As Label
    Friend WithEvents Label123 As Label
    Friend WithEvents lblNombreCliente As Label
    Friend WithEvents Label125 As Label
    Friend WithEvents Label54 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Line1 As Line
    Friend WithEvents Line2 As Line
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Line3 As Line
    Private dtRecibos As DataTable = Nothing
    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub
#Region "ActiveReports Designer generated code"
    Private WithEvents PageHeader As DataDynamics.ActiveReports.PageHeader = Nothing
    Private WithEvents Detail As DataDynamics.ActiveReports.Detail = Nothing
    Private WithEvents PageFooter As DataDynamics.ActiveReports.PageFooter = Nothing
    Private Label5 As DataDynamics.ActiveReports.Label = Nothing
    Private Label9 As DataDynamics.ActiveReports.Label = Nothing
    Private lblNumeroRecibo As DataDynamics.ActiveReports.Label = Nothing
    Private Label42 As DataDynamics.ActiveReports.Label = Nothing
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(actrptRecibosCajaTicket))
        Me.Detail = New DataDynamics.ActiveReports.Detail()
        Me.Label9 = New DataDynamics.ActiveReports.Label()
        Me.Label6 = New DataDynamics.ActiveReports.Label()
        Me.Label42 = New DataDynamics.ActiveReports.Label()
        Me.lblNumeroRecibo = New DataDynamics.ActiveReports.Label()
        Me.PageHeader = New DataDynamics.ActiveReports.PageHeader()
        Me.Label5 = New DataDynamics.ActiveReports.Label()
        Me.Label127 = New DataDynamics.ActiveReports.Label()
        Me.Label2 = New DataDynamics.ActiveReports.Label()
        Me.Label136 = New DataDynamics.ActiveReports.Label()
        Me.Label43 = New DataDynamics.ActiveReports.Label()
        Me.Label137 = New DataDynamics.ActiveReports.Label()
        Me.Label138 = New DataDynamics.ActiveReports.Label()
        Me.Label44 = New DataDynamics.ActiveReports.Label()
        Me.lblUsuario = New DataDynamics.ActiveReports.Label()
        Me.lblImpresion = New DataDynamics.ActiveReports.Label()
        Me.Label46 = New DataDynamics.ActiveReports.Label()
        Me.Label126 = New DataDynamics.ActiveReports.Label()
        Me.lblDia = New DataDynamics.ActiveReports.Label()
        Me.lblMes = New DataDynamics.ActiveReports.Label()
        Me.lblAnio = New DataDynamics.ActiveReports.Label()
        Me.Label123 = New DataDynamics.ActiveReports.Label()
        Me.lblNombreCliente = New DataDynamics.ActiveReports.Label()
        Me.Label125 = New DataDynamics.ActiveReports.Label()
        Me.Label54 = New DataDynamics.ActiveReports.Label()
        Me.Label1 = New DataDynamics.ActiveReports.Label()
        Me.Line1 = New DataDynamics.ActiveReports.Line()
        Me.Label4 = New DataDynamics.ActiveReports.Label()
        Me.PageFooter = New DataDynamics.ActiveReports.PageFooter()
        Me.Line2 = New DataDynamics.ActiveReports.Line()
        Me.Label3 = New DataDynamics.ActiveReports.Label()
        Me.Line3 = New DataDynamics.ActiveReports.Line()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label42, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblNumeroRecibo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label127, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label136, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label43, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label137, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label138, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label44, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblUsuario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblImpresion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label46, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label126, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblDia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblMes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblAnio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label123, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblNombreCliente, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label125, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label54, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.ColumnSpacing = 0!
        Me.Detail.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label9, Me.Label6})
        Me.Detail.Height = 0.395833!
        Me.Detail.Name = "Detail"
        '
        'Label9
        '
        Me.Label9.DataField = "DescripcionPago"
        Me.Label9.Height = 0.339!
        Me.Label9.HyperLink = Nothing
        Me.Label9.Left = 0.032!
        Me.Label9.Name = "Label9"
        Me.Label9.Style = "ddo-char-set: 1; text-align: left; font-size: 11pt"
        Me.Label9.Text = ""
        Me.Label9.Top = 0!
        Me.Label9.Width = 1.585!
        '
        'Label6
        '
        Me.Label6.DataField = "MontoAPagarFactura"
        Me.Label6.Height = 0.229!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 1.66!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "ddo-char-set: 1; text-align: right; font-size: 11pt"
        Me.Label6.Text = ""
        Me.Label6.Top = 0!
        Me.Label6.Width = 0.8950001!
        '
        'Label42
        '
        Me.Label42.Height = 0.323!
        Me.Label42.HyperLink = Nothing
        Me.Label42.Left = 0.2!
        Me.Label42.Name = "Label42"
        Me.Label42.Style = "text-align: center; font-weight: bold; font-size: 18pt; vertical-align: middle"
        Me.Label42.Text = "ANULADO"
        Me.Label42.Top = 2.64!
        Me.Label42.Visible = False
        Me.Label42.Width = 2.238!
        '
        'lblNumeroRecibo
        '
        Me.lblNumeroRecibo.Height = 0.1875!
        Me.lblNumeroRecibo.HyperLink = Nothing
        Me.lblNumeroRecibo.Left = 0.675!
        Me.lblNumeroRecibo.Name = "lblNumeroRecibo"
        Me.lblNumeroRecibo.Style = "text-align: left"
        Me.lblNumeroRecibo.Text = "NumeroRecibo"
        Me.lblNumeroRecibo.Top = 1.51!
        Me.lblNumeroRecibo.Width = 1.87!
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label5, Me.lblNumeroRecibo, Me.Label127, Me.Label2, Me.Label136, Me.Label43, Me.Label137, Me.Label138, Me.Label44, Me.lblUsuario, Me.lblImpresion, Me.Label46, Me.Label126, Me.lblDia, Me.lblMes, Me.lblAnio, Me.Label123, Me.lblNombreCliente, Me.Label125, Me.Label54, Me.Label1, Me.Label42, Me.Line1, Me.Label4})
        Me.PageHeader.Height = 3.34875!
        Me.PageHeader.Name = "PageHeader"
        '
        'Label5
        '
        Me.Label5.Height = 0.1875!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 0.675!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "text-align: right; font-size: 11pt"
        Me.Label5.Text = "Monto"
        Me.Label5.Top = 2.388!
        Me.Label5.Width = 1.84!
        '
        'Label127
        '
        Me.Label127.Height = 0.1875!
        Me.Label127.HyperLink = Nothing
        Me.Label127.Left = 0.035!
        Me.Label127.Name = "Label127"
        Me.Label127.Style = "ddo-char-set: 0; text-align: center; font-weight: normal; font-size: 9.75pt; font" &
    "-family: Arial"
        Me.Label127.Text = "Nombre Empresa"
        Me.Label127.Top = 0!
        Me.Label127.Width = 2.52!
        '
        'Label2
        '
        Me.Label2.Height = 0.1875!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 0.02!
        Me.Label2.Name = "Label2"
        Me.Label2.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label2.Text = "Dirección:"
        Me.Label2.Top = 0.24!
        Me.Label2.Width = 0.63!
        '
        'Label136
        '
        Me.Label136.Height = 0.348!
        Me.Label136.HyperLink = Nothing
        Me.Label136.Left = 0.675!
        Me.Label136.Name = "Label136"
        Me.Label136.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial; vertica" &
    "l-align: top"
        Me.Label136.Text = "Direccion"
        Me.Label136.Top = 0.227!
        Me.Label136.Width = 1.86!
        '
        'Label43
        '
        Me.Label43.Height = 0.1875!
        Me.Label43.HyperLink = Nothing
        Me.Label43.Left = 0.11!
        Me.Label43.Name = "Label43"
        Me.Label43.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label43.Text = "Teléono:"
        Me.Label43.Top = 0.595!
        Me.Label43.Width = 0.54!
        '
        'Label137
        '
        Me.Label137.Height = 0.1875!
        Me.Label137.HyperLink = Nothing
        Me.Label137.Left = 0.675!
        Me.Label137.Name = "Label137"
        Me.Label137.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.Label137.Text = "Telefono"
        Me.Label137.Top = 0.595!
        Me.Label137.Width = 1.86!
        '
        'Label138
        '
        Me.Label138.Height = 0.1875!
        Me.Label138.HyperLink = Nothing
        Me.Label138.Left = 0.075!
        Me.Label138.Name = "Label138"
        Me.Label138.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.Label138.Text = "RUC"
        Me.Label138.Top = 0.813!
        Me.Label138.Width = 2.48!
        '
        'Label44
        '
        Me.Label44.Height = 0.1875!
        Me.Label44.HyperLink = Nothing
        Me.Label44.Left = 0.11!
        Me.Label44.Name = "Label44"
        Me.Label44.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label44.Text = "Usuario:"
        Me.Label44.Top = 1.04!
        Me.Label44.Width = 0.54!
        '
        'lblUsuario
        '
        Me.lblUsuario.DataField = "Usuario"
        Me.lblUsuario.Height = 0.1875!
        Me.lblUsuario.HyperLink = Nothing
        Me.lblUsuario.Left = 0.675!
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.lblUsuario.Text = ""
        Me.lblUsuario.Top = 1.04!
        Me.lblUsuario.Width = 1.87!
        '
        'lblImpresion
        '
        Me.lblImpresion.Height = 0.1875!
        Me.lblImpresion.HyperLink = Nothing
        Me.lblImpresion.Left = 0.675!
        Me.lblImpresion.Name = "lblImpresion"
        Me.lblImpresion.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.lblImpresion.Text = ""
        Me.lblImpresion.Top = 1.26!
        Me.lblImpresion.Width = 1.88!
        '
        'Label46
        '
        Me.Label46.Height = 0.1875!
        Me.Label46.HyperLink = Nothing
        Me.Label46.Left = 0.08999999!
        Me.Label46.Name = "Label46"
        Me.Label46.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label46.Text = "Impreso:"
        Me.Label46.Top = 1.26!
        Me.Label46.Width = 0.56!
        '
        'Label126
        '
        Me.Label126.Height = 0.1875!
        Me.Label126.HyperLink = Nothing
        Me.Label126.Left = 0.15!
        Me.Label126.Name = "Label126"
        Me.Label126.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label126.Text = "Recibo:"
        Me.Label126.Top = 1.51!
        Me.Label126.Width = 0.5!
        '
        'lblDia
        '
        Me.lblDia.Height = 0.1875!
        Me.lblDia.HyperLink = Nothing
        Me.lblDia.Left = 0.678!
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.lblDia.Text = ""
        Me.lblDia.Top = 1.78!
        Me.lblDia.Width = 0.252!
        '
        'lblMes
        '
        Me.lblMes.Height = 0.1875!
        Me.lblMes.HyperLink = Nothing
        Me.lblMes.Left = 0.951!
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.lblMes.Text = ""
        Me.lblMes.Top = 1.78!
        Me.lblMes.Width = 0.3125!
        '
        'lblAnio
        '
        Me.lblAnio.Height = 0.1875!
        Me.lblAnio.HyperLink = Nothing
        Me.lblAnio.Left = 1.284!
        Me.lblAnio.Name = "lblAnio"
        Me.lblAnio.Style = "ddo-char-set: 0; text-align: left; font-size: 9.75pt; font-family: Arial"
        Me.lblAnio.Text = ""
        Me.lblAnio.Top = 1.78!
        Me.lblAnio.Width = 0.5930002!
        '
        'Label123
        '
        Me.Label123.Height = 0.1875!
        Me.Label123.HyperLink = Nothing
        Me.Label123.Left = 0.2!
        Me.Label123.Name = "Label123"
        Me.Label123.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label123.Text = "Fecha:"
        Me.Label123.Top = 1.7805!
        Me.Label123.Width = 0.45!
        '
        'lblNombreCliente
        '
        Me.lblNombreCliente.DataField = "CliNombre"
        Me.lblNombreCliente.Height = 0.3180001!
        Me.lblNombreCliente.HyperLink = Nothing
        Me.lblNombreCliente.Left = 0.675!
        Me.lblNombreCliente.Name = "lblNombreCliente"
        Me.lblNombreCliente.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.lblNombreCliente.Text = ""
        Me.lblNombreCliente.Top = 2.024!
        Me.lblNombreCliente.Width = 1.87!
        '
        'Label125
        '
        Me.Label125.Height = 0.1875!
        Me.Label125.HyperLink = Nothing
        Me.Label125.Left = 0.157!
        Me.Label125.Name = "Label125"
        Me.Label125.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label125.Text = "Cliente:"
        Me.Label125.Top = 2.024!
        Me.Label125.Width = 0.493!
        '
        'Label54
        '
        Me.Label54.Height = 0.1875!
        Me.Label54.HyperLink = Nothing
        Me.Label54.Left = 0.157!
        Me.Label54.Name = "Label54"
        Me.Label54.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label54.Text = "Monto:"
        Me.Label54.Top = 2.388!
        Me.Label54.Width = 0.493!
        '
        'Label1
        '
        Me.Label1.Height = 0.1875!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 0.11!
        Me.Label1.Name = "Label1"
        Me.Label1.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label1.Text = "Detalle Recibo"
        Me.Label1.Top = 3.02!
        Me.Label1.Width = 0.962!
        '
        'Line1
        '
        Me.Line1.Height = 0!
        Me.Line1.Left = 0!
        Me.Line1.LineStyle = DataDynamics.ActiveReports.LineStyle.Dash
        Me.Line1.LineWeight = 1.0!
        Me.Line1.Name = "Line1"
        Me.Line1.Top = 3.28!
        Me.Line1.Width = 2.625!
        Me.Line1.X1 = 0!
        Me.Line1.X2 = 2.625!
        Me.Line1.Y1 = 3.28!
        Me.Line1.Y2 = 3.28!
        '
        'Label4
        '
        Me.Label4.Height = 0.1875!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 1.85!
        Me.Label4.Name = "Label4"
        Me.Label4.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label4.Text = "Monto"
        Me.Label4.Top = 3.02!
        Me.Label4.Width = 0.665!
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Line2, Me.Label3, Me.Line3})
        Me.PageFooter.Height = 1.145139!
        Me.PageFooter.Name = "PageFooter"
        '
        'Line2
        '
        Me.Line2.Height = 0!
        Me.Line2.Left = 0.26!
        Me.Line2.LineStyle = DataDynamics.ActiveReports.LineStyle.Dash
        Me.Line2.LineWeight = 1.0!
        Me.Line2.Name = "Line2"
        Me.Line2.Top = 0.7600001!
        Me.Line2.Width = 2.0!
        Me.Line2.X1 = 0.26!
        Me.Line2.X2 = 2.26!
        Me.Line2.Y1 = 0.7600001!
        Me.Line2.Y2 = 0.7600001!
        '
        'Label3
        '
        Me.Label3.Height = 0.1875!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 0.53!
        Me.Label3.Name = "Label3"
        Me.Label3.Style = "ddo-char-set: 0; font-size: 9.75pt; font-family: Arial"
        Me.Label3.Text = "Recibi Conforme"
        Me.Label3.Top = 0.82!
        Me.Label3.Width = 1.191!
        '
        'Line3
        '
        Me.Line3.Height = 0!
        Me.Line3.Left = 0!
        Me.Line3.LineStyle = DataDynamics.ActiveReports.LineStyle.Dash
        Me.Line3.LineWeight = 1.0!
        Me.Line3.Name = "Line3"
        Me.Line3.Top = 0.05!
        Me.Line3.Width = 2.625!
        Me.Line3.X1 = 0!
        Me.Line3.X2 = 2.625!
        Me.Line3.Y1 = 0.05!
        Me.Line3.Y2 = 0.05!
        '
        'actrptRecibosCajaTicket
        '
        Me.MasterReport = False
        Me.PageSettings.Margins.Bottom = 0.2!
        Me.PageSettings.Margins.Left = 0.5!
        Me.PageSettings.Margins.Right = 0.5!
        Me.PageSettings.Margins.Top = 0.2!
        Me.PageSettings.PaperHeight = 11.0!
        Me.PageSettings.PaperWidth = 8.5!
        Me.PrintWidth = 2.629583!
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
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label42, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblNumeroRecibo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label127, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label136, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label43, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label137, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label138, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label44, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblUsuario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblImpresion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label46, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label126, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblDia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblMes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblAnio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label123, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblNombreCliente, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label125, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label54, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

#End Region

    Private _NumeroRecibo As String
    Public Property NumeroRecibo() As String
        Get
            Return (_NumeroRecibo)
        End Get
        Set(ByVal value As String)
            _NumeroRecibo = value
        End Set
    End Property
    Private Sub actrptRecibosCajaTicket_ReportStart(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart
        Dim dtAgencia As DataTable = Nothing
        Try
            lblImpresion.Text = System.DateTime.Now.ToString()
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

            'ObtieneInformacionRecibo()
            ObtieneDTInformacionRecibo()
            If Not dtRecibos Is Nothing Then
                If dtRecibos.Rows.Count > 0 Then
                    'Label.Text = dtRecibos.Rows(0).Item("fecha")
                    'Label1.Text = dtRecibos.Rows(0).Item("NumeroRecibido")
                    Label3.Text = dtRecibos.Rows(0).Item("CodigoCliente")
                    'Label4.Text = NumPalabra(dtRecibos.Rows(0).Item("MontoRecibo"))
                    'Label5.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    Label5.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    'Label49.Text = dtRecibos.Rows(0).Item("cta_contable")
                    'Label50.Text = dtRecibos.Rows(0).Item("numchqtarj")
                    'Label51.Text = dtRecibos.Rows(0).Item("nombrebanco")
                    'lblNoDeposito.Text = dtRecibos.Rows(0).Item("NoDeposito")
                    'Label52.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    'Label53.Text = Format(SUConversiones.ConvierteADouble(dtRecibos.Rows(0).Item("montoRecibo")), "#,##0.#0")
                    lblNumeroRecibo.Text = dtRecibos.Rows(0).Item("NumeroRecibo")
                    lblNombreCliente.Text = dtRecibos.Rows(0).Item("NombreCliente")
                    lblUsuario.Text = dtRecibos.Rows(0).Item("NombreUsuario")
                    lblDia.Text = dtRecibos.Rows(0).Item("Dia")
                    lblMes.Text = dtRecibos.Rows(0).Item("Mes")
                    lblAnio.Text = dtRecibos.Rows(0).Item("Anio")
                    'Label41.Text = dtRecibos.Rows(0).Item("reciboprov")
                    If dtRecibos.Rows(0).Item("ANULADO") = "ANULADO" Then
                        Label42.Visible = True
                    End If
                    'txtAnio.Text = dtRecibos.Rows(0).Item("Anio")
                End If
            End If
            'If Not drRecibos Is Nothing Then
            '    While drRecibos.Read
            '        'drRecibos.GetName("fecha")
            '        Label.Text = drRecibos.Item("fecha")
            '        Label1.Text = drRecibos.Item("NumeroRecibido")
            '        Label3.Text = drRecibos.Item("CodigoCliente")
            '        Label4.Text = NumPalabra(drRecibos.Item("Monto"))
            '        Label5.Text = Format(SUConversiones.ConvierteADouble(drRecibos.Item("monto")), "#,##0.#0")
            '        Label49.Text = drRecibos.Item("cta_contable")
            '        Label50.Text = drRecibos.Item("numchqtarj")
            '        Label51.Text = drRecibos.Item("nombrebanco")
            '        Label52.Text = Format(SUConversiones.ConvierteADouble(drRecibos.Item("monto")), "#,##0.#0")
            '        Label53.Text = Format(SUConversiones.ConvierteADouble(drRecibos.Item("monto")), "#,##0.#0")
            '        Label54.Text = drRecibos.Item("NumeroRecibo")
            '        Label41.Text = drRecibos.Item("NumeroRecibido")
            '        If drRecibos.Item("ANULADO") = "ANULADO" Then
            '            Label42.Visible = True
            '        End If
            '        txtAnio.Text = drRecibos.Item("Anio")
            '    End While
            '    'drRecibos.Close()
            'End If
            'Label.Text = arrRecibosExtra(0)
            'Label1.Text = arrRecibosExtra(9)
            'Label2.Text = arrRecibosExtra(1)
            'Label3.Text = arrRecibosExtra(2)
            'Label4.Text = NumPalabra(arrRecibosExtra(3))
            'Label5.Text = arrRecibosExtra(3)
            'Label49.Text = arrRecibosExtra(4)
            'Label50.Text = arrRecibosExtra(5)
            'Label51.Text = arrRecibosExtra(6)
            'Label52.Text = arrRecibosExtra(3)
            'Label53.Text = arrRecibosExtra(3)
            'Label54.Text = arrRecibosExtra(7)
            'Label41.Text = arrRecibosExtra(8)
            'If Label50.Text <> "" Then
            '    Label52.Visible = True
            '    Label53.Visible = True
            'Else
            '    Label52.Visible = True
            '    Label53.Visible = True
            'End If
            'If arrRecibosExtra(10) = "ANULADO" Then
            '    Label42.Visible = True
            'End If
            'txtAnio.Text = arrRecibosExtra(11)
            Me.Document.Printer.PrinterName = ""
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "actrptRecibosCajaTicket"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            Exit Sub
        End Try
    End Sub

    Private Sub Detail_Format(ByVal sender As Object, ByVal e As System.EventArgs) Handles Detail.Format

        Try
            'If Not dtRecibos Is Nothing Then
            '    If dtRecibos.Rows.Count > 0 Then
            '        Label9.Text = dtRecibos.Rows(0).Item("DescripcionPago")
            '        'Label10.Text = dtRecibos.Rows(0).Item("MontoAPagarFactura")
            '        'Label11.Text = dtRecibos.Rows(0).Item("interes")
            '        'Label12.Text = dtRecibos.Rows(0).Item("mantvlr")

            '        'If dtRecibos.Rows.Count >= 2 Then
            '        '    Label13.Text = dtRecibos.Rows(1).Item("DescripcionPago")
            '        '    Label14.Text = dtRecibos.Rows(1).Item("MontoAPagarFactura")
            '        '    Label15.Text = dtRecibos.Rows(1).Item("interes")
            '        '    Label16.Text = dtRecibos.Rows(1).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 3 Then
            '        '    Label17.Text = dtRecibos.Rows(2).Item("DescripcionPago")
            '        '    Label18.Text = dtRecibos.Rows(2).Item("MontoAPagarFactura")
            '        '    Label19.Text = dtRecibos.Rows(2).Item("interes")
            '        '    Label20.Text = dtRecibos.Rows(2).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 4 Then
            '        '    Label21.Text = dtRecibos.Rows(3).Item("DescripcionPago")
            '        '    Label22.Text = dtRecibos.Rows(3).Item("MontoAPagarFactura")
            '        '    Label23.Text = dtRecibos.Rows(3).Item("interes")
            '        '    Label24.Text = dtRecibos.Rows(3).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 5 Then
            '        '    Label25.Text = dtRecibos.Rows(4).Item("DescripcionPago")
            '        '    Label26.Text = dtRecibos.Rows(4).Item("MontoAPagarFactura")
            '        '    Label27.Text = dtRecibos.Rows(4).Item("interes")
            '        '    Label28.Text = dtRecibos.Rows(4).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 6 Then
            '        '    Label29.Text = dtRecibos.Rows(5).Item("DescripcionPago")
            '        '    Label30.Text = dtRecibos.Rows(5).Item("MontoAPagarFactura")
            '        '    Label31.Text = dtRecibos.Rows(5).Item("interes")
            '        '    Label32.Text = dtRecibos.Rows(5).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 7 Then
            '        '    Label33.Text = dtRecibos.Rows(6).Item("DescripcionPago")
            '        '    Label34.Text = dtRecibos.Rows(6).Item("MontoAPagarFactura")
            '        '    Label35.Text = dtRecibos.Rows(6).Item("interes")
            '        '    Label36.Text = dtRecibos.Rows(6).Item("mantvlr")
            '        'End If
            '        'If dtRecibos.Rows.Count >= 8 Then
            '        '    Label37.Text = dtRecibos.Rows(7).Item("DescripcionPago")
            '        '    Label38.Text = dtRecibos.Rows(7).Item("MontoAPagarFactura")
            '        '    Label39.Text = dtRecibos.Rows(7).Item("interes")
            '        '    Label40.Text = dtRecibos.Rows(7).Item("mantvlr")
            '        'End If

            '    Else
            '        MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            '        Exit Sub
            '    End If
            'Else
            '    MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            '    Exit Sub
            'End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "actrptRecibosCajaTicket"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error no se puedo generar el reporte correctamente, favor reimprimir", MsgBoxStyle.Critical)
            Exit Sub
        End Try

    End Sub

    Private Sub actrptRecibosCajaTicket_ReportEnd(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportEnd
        Me.Document.Print(True, False)
        'If intRptImpRecibos = 1 Then
        '    Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom
        '    Me.PageSettings.PaperHeight = 11.0F
        '    Me.PageSettings.PaperWidth = 7.0F
        '    Me.Document.Print(True, False)
        'End If

    End Sub

    Private Sub ObtieneInformacionRecibo()
        Try
            drRecibos = RNRecibos.ObtenerInformacionRecibo(NumeroRecibo)
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = "RNRecibos"
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, sSentenciaSql, ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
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
        End Try
    End Sub

    Private Sub PageHeader_Format(sender As Object, e As EventArgs) Handles PageHeader.Format

    End Sub
End Class
