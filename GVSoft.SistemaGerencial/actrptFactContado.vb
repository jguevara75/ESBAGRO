Imports System
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document

Public Class actrptFactContado
    Inherits DataDynamics.ActiveReports.ActiveReport
    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub
#Region "ActiveReports Designer generated code"
    Private WithEvents PageHeader As DataDynamics.ActiveReports.PageHeader = Nothing
    Private WithEvents Detail As DataDynamics.ActiveReports.Detail = Nothing
    Private WithEvents PageFooter As DataDynamics.ActiveReports.PageFooter = Nothing
    Private Label As DataDynamics.ActiveReports.Label = Nothing
    Private Label1 As DataDynamics.ActiveReports.Label = Nothing
    Private Label2 As DataDynamics.ActiveReports.Label = Nothing
    Private Label3 As DataDynamics.ActiveReports.Label = Nothing
    Private Label4 As DataDynamics.ActiveReports.Label = Nothing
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
    Private Label15 As DataDynamics.ActiveReports.Label = Nothing
    Private Label16 As DataDynamics.ActiveReports.Label = Nothing
    Private Label17 As DataDynamics.ActiveReports.Label = Nothing
    Private Label18 As DataDynamics.ActiveReports.Label = Nothing
    Private Label19 As DataDynamics.ActiveReports.Label = Nothing
    Private Label20 As DataDynamics.ActiveReports.Label = Nothing
    Private Label21 As DataDynamics.ActiveReports.Label = Nothing
    Private Label22 As DataDynamics.ActiveReports.Label = Nothing
    Private Label23 As DataDynamics.ActiveReports.Label = Nothing
    Private Label24 As DataDynamics.ActiveReports.Label = Nothing
    Private Label25 As DataDynamics.ActiveReports.Label = Nothing
    Private Label26 As DataDynamics.ActiveReports.Label = Nothing
    Private Label27 As DataDynamics.ActiveReports.Label = Nothing
    Private Label28 As DataDynamics.ActiveReports.Label = Nothing
    Private Label29 As DataDynamics.ActiveReports.Label = Nothing
    Private Label30 As DataDynamics.ActiveReports.Label = Nothing
    Private Label31 As DataDynamics.ActiveReports.Label = Nothing
    Private Label32 As DataDynamics.ActiveReports.Label = Nothing
    Private Label33 As DataDynamics.ActiveReports.Label = Nothing
    Private Label34 As DataDynamics.ActiveReports.Label = Nothing
    Private Label35 As DataDynamics.ActiveReports.Label = Nothing
    Private Label36 As DataDynamics.ActiveReports.Label = Nothing
    Private Label37 As DataDynamics.ActiveReports.Label = Nothing
    Private Label38 As DataDynamics.ActiveReports.Label = Nothing
    Private Label39 As DataDynamics.ActiveReports.Label = Nothing
    Private Label40 As DataDynamics.ActiveReports.Label = Nothing
    Private Label41 As DataDynamics.ActiveReports.Label = Nothing
    Private Label42 As DataDynamics.ActiveReports.Label = Nothing
    Private Label43 As DataDynamics.ActiveReports.Label = Nothing
    Private Label44 As DataDynamics.ActiveReports.Label = Nothing
    Private Label45 As DataDynamics.ActiveReports.Label = Nothing
    Private Label46 As DataDynamics.ActiveReports.Label = Nothing
    Private Label47 As DataDynamics.ActiveReports.Label = Nothing
    Private Label48 As DataDynamics.ActiveReports.Label = Nothing
    Private Label49 As DataDynamics.ActiveReports.Label = Nothing
    Private Label50 As DataDynamics.ActiveReports.Label = Nothing
    Private Label51 As DataDynamics.ActiveReports.Label = Nothing
    Private Label52 As DataDynamics.ActiveReports.Label = Nothing
    Private Label53 As DataDynamics.ActiveReports.Label = Nothing
    Private Label54 As DataDynamics.ActiveReports.Label = Nothing
    Private Label55 As DataDynamics.ActiveReports.Label = Nothing
    Private Label56 As DataDynamics.ActiveReports.Label = Nothing
    Private Label57 As DataDynamics.ActiveReports.Label = Nothing
    Private Label58 As DataDynamics.ActiveReports.Label = Nothing
    Private Label59 As DataDynamics.ActiveReports.Label = Nothing
    Private Label60 As DataDynamics.ActiveReports.Label = Nothing
    Private Label61 As DataDynamics.ActiveReports.Label = Nothing
    Private Label62 As DataDynamics.ActiveReports.Label = Nothing
    Private Label63 As DataDynamics.ActiveReports.Label = Nothing
    Private Label64 As DataDynamics.ActiveReports.Label = Nothing
    Private Label65 As DataDynamics.ActiveReports.Label = Nothing
    Private Label66 As DataDynamics.ActiveReports.Label = Nothing
    Private Label67 As DataDynamics.ActiveReports.Label = Nothing
    Private Label68 As DataDynamics.ActiveReports.Label = Nothing
    Private Label69 As DataDynamics.ActiveReports.Label = Nothing
    Private Label70 As DataDynamics.ActiveReports.Label = Nothing
    Private Label71 As DataDynamics.ActiveReports.Label = Nothing
    Private Label72 As DataDynamics.ActiveReports.Label = Nothing
    Private Label73 As DataDynamics.ActiveReports.Label = Nothing
    Private Label74 As DataDynamics.ActiveReports.Label = Nothing
    Private Label75 As DataDynamics.ActiveReports.Label = Nothing
    Private Label76 As DataDynamics.ActiveReports.Label = Nothing
    Private Label77 As DataDynamics.ActiveReports.Label = Nothing
    Private Label78 As DataDynamics.ActiveReports.Label = Nothing
    Private Label79 As DataDynamics.ActiveReports.Label = Nothing
    Private Label80 As DataDynamics.ActiveReports.Label = Nothing
    Private Label81 As DataDynamics.ActiveReports.Label = Nothing
    Private Label82 As DataDynamics.ActiveReports.Label = Nothing
    Private Label83 As DataDynamics.ActiveReports.Label = Nothing
    Private Label84 As DataDynamics.ActiveReports.Label = Nothing
    Private Label85 As DataDynamics.ActiveReports.Label = Nothing
    Private Label86 As DataDynamics.ActiveReports.Label = Nothing
    Private Label87 As DataDynamics.ActiveReports.Label = Nothing
    Private Label88 As DataDynamics.ActiveReports.Label = Nothing
    Private Label89 As DataDynamics.ActiveReports.Label = Nothing
    Private Label90 As DataDynamics.ActiveReports.Label = Nothing
    Private Label91 As DataDynamics.ActiveReports.Label = Nothing
    Private Label92 As DataDynamics.ActiveReports.Label = Nothing
    Private Label93 As DataDynamics.ActiveReports.Label = Nothing
    Private Label94 As DataDynamics.ActiveReports.Label = Nothing
    Private Label95 As DataDynamics.ActiveReports.Label = Nothing
    Private Label96 As DataDynamics.ActiveReports.Label = Nothing
    Private Label97 As DataDynamics.ActiveReports.Label = Nothing
    Private Label98 As DataDynamics.ActiveReports.Label = Nothing
    Private Label99 As DataDynamics.ActiveReports.Label = Nothing
    Private Label100 As DataDynamics.ActiveReports.Label = Nothing
    Private Label101 As DataDynamics.ActiveReports.Label = Nothing
    Private Label102 As DataDynamics.ActiveReports.Label = Nothing
    Private Label103 As DataDynamics.ActiveReports.Label = Nothing
    Private Label104 As DataDynamics.ActiveReports.Label = Nothing
    Private Label106 As DataDynamics.ActiveReports.Label = Nothing
    Private Label107 As DataDynamics.ActiveReports.Label = Nothing
    Private Label108 As DataDynamics.ActiveReports.Label = Nothing
    Private Label109 As DataDynamics.ActiveReports.Label = Nothing
    Private Label110 As DataDynamics.ActiveReports.Label = Nothing
    Private Label111 As DataDynamics.ActiveReports.Label = Nothing
    Private WithEvents Label114 As DataDynamics.ActiveReports.Label
    Private WithEvents Label115 As DataDynamics.ActiveReports.Label
    Private WithEvents Label116 As DataDynamics.ActiveReports.Label
    Private WithEvents Label117 As DataDynamics.ActiveReports.Label
    Private WithEvents Label118 As DataDynamics.ActiveReports.Label
    Private WithEvents Label119 As DataDynamics.ActiveReports.Label
    Private WithEvents Label120 As DataDynamics.ActiveReports.Label
    Private WithEvents Label121 As DataDynamics.ActiveReports.Label
    Private WithEvents Label122 As DataDynamics.ActiveReports.Label
    Private WithEvents Label123 As DataDynamics.ActiveReports.Label
    Private WithEvents Label124 As DataDynamics.ActiveReports.Label
    Private WithEvents Label127 As DataDynamics.ActiveReports.Label
    Private WithEvents Label128 As DataDynamics.ActiveReports.Label
    Private WithEvents Label129 As DataDynamics.ActiveReports.Label
    Private WithEvents lblDireccion As DataDynamics.ActiveReports.Label
    Private Label113 As DataDynamics.ActiveReports.Label = Nothing
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(actrptFactContado))
        Me.Detail = New DataDynamics.ActiveReports.Detail
        Me.Label5 = New DataDynamics.ActiveReports.Label
        Me.Label6 = New DataDynamics.ActiveReports.Label
        Me.Label7 = New DataDynamics.ActiveReports.Label
        Me.Label8 = New DataDynamics.ActiveReports.Label
        Me.Label9 = New DataDynamics.ActiveReports.Label
        Me.Label10 = New DataDynamics.ActiveReports.Label
        Me.Label11 = New DataDynamics.ActiveReports.Label
        Me.Label12 = New DataDynamics.ActiveReports.Label
        Me.Label13 = New DataDynamics.ActiveReports.Label
        Me.Label14 = New DataDynamics.ActiveReports.Label
        Me.Label15 = New DataDynamics.ActiveReports.Label
        Me.Label16 = New DataDynamics.ActiveReports.Label
        Me.Label17 = New DataDynamics.ActiveReports.Label
        Me.Label18 = New DataDynamics.ActiveReports.Label
        Me.Label19 = New DataDynamics.ActiveReports.Label
        Me.Label20 = New DataDynamics.ActiveReports.Label
        Me.Label21 = New DataDynamics.ActiveReports.Label
        Me.Label22 = New DataDynamics.ActiveReports.Label
        Me.Label23 = New DataDynamics.ActiveReports.Label
        Me.Label24 = New DataDynamics.ActiveReports.Label
        Me.Label25 = New DataDynamics.ActiveReports.Label
        Me.Label26 = New DataDynamics.ActiveReports.Label
        Me.Label27 = New DataDynamics.ActiveReports.Label
        Me.Label28 = New DataDynamics.ActiveReports.Label
        Me.Label29 = New DataDynamics.ActiveReports.Label
        Me.Label30 = New DataDynamics.ActiveReports.Label
        Me.Label31 = New DataDynamics.ActiveReports.Label
        Me.Label32 = New DataDynamics.ActiveReports.Label
        Me.Label33 = New DataDynamics.ActiveReports.Label
        Me.Label34 = New DataDynamics.ActiveReports.Label
        Me.Label35 = New DataDynamics.ActiveReports.Label
        Me.Label36 = New DataDynamics.ActiveReports.Label
        Me.Label37 = New DataDynamics.ActiveReports.Label
        Me.Label38 = New DataDynamics.ActiveReports.Label
        Me.Label39 = New DataDynamics.ActiveReports.Label
        Me.Label40 = New DataDynamics.ActiveReports.Label
        Me.Label41 = New DataDynamics.ActiveReports.Label
        Me.Label42 = New DataDynamics.ActiveReports.Label
        Me.Label43 = New DataDynamics.ActiveReports.Label
        Me.Label44 = New DataDynamics.ActiveReports.Label
        Me.Label45 = New DataDynamics.ActiveReports.Label
        Me.Label46 = New DataDynamics.ActiveReports.Label
        Me.Label47 = New DataDynamics.ActiveReports.Label
        Me.Label48 = New DataDynamics.ActiveReports.Label
        Me.Label49 = New DataDynamics.ActiveReports.Label
        Me.Label50 = New DataDynamics.ActiveReports.Label
        Me.Label51 = New DataDynamics.ActiveReports.Label
        Me.Label52 = New DataDynamics.ActiveReports.Label
        Me.Label53 = New DataDynamics.ActiveReports.Label
        Me.Label54 = New DataDynamics.ActiveReports.Label
        Me.Label55 = New DataDynamics.ActiveReports.Label
        Me.Label56 = New DataDynamics.ActiveReports.Label
        Me.Label57 = New DataDynamics.ActiveReports.Label
        Me.Label58 = New DataDynamics.ActiveReports.Label
        Me.Label59 = New DataDynamics.ActiveReports.Label
        Me.Label60 = New DataDynamics.ActiveReports.Label
        Me.Label61 = New DataDynamics.ActiveReports.Label
        Me.Label62 = New DataDynamics.ActiveReports.Label
        Me.Label63 = New DataDynamics.ActiveReports.Label
        Me.Label64 = New DataDynamics.ActiveReports.Label
        Me.Label65 = New DataDynamics.ActiveReports.Label
        Me.Label66 = New DataDynamics.ActiveReports.Label
        Me.Label67 = New DataDynamics.ActiveReports.Label
        Me.Label68 = New DataDynamics.ActiveReports.Label
        Me.Label69 = New DataDynamics.ActiveReports.Label
        Me.Label70 = New DataDynamics.ActiveReports.Label
        Me.Label71 = New DataDynamics.ActiveReports.Label
        Me.Label72 = New DataDynamics.ActiveReports.Label
        Me.Label73 = New DataDynamics.ActiveReports.Label
        Me.Label74 = New DataDynamics.ActiveReports.Label
        Me.Label75 = New DataDynamics.ActiveReports.Label
        Me.Label76 = New DataDynamics.ActiveReports.Label
        Me.Label77 = New DataDynamics.ActiveReports.Label
        Me.Label78 = New DataDynamics.ActiveReports.Label
        Me.Label79 = New DataDynamics.ActiveReports.Label
        Me.Label80 = New DataDynamics.ActiveReports.Label
        Me.Label81 = New DataDynamics.ActiveReports.Label
        Me.Label82 = New DataDynamics.ActiveReports.Label
        Me.Label83 = New DataDynamics.ActiveReports.Label
        Me.Label84 = New DataDynamics.ActiveReports.Label
        Me.Label85 = New DataDynamics.ActiveReports.Label
        Me.Label86 = New DataDynamics.ActiveReports.Label
        Me.Label87 = New DataDynamics.ActiveReports.Label
        Me.Label88 = New DataDynamics.ActiveReports.Label
        Me.Label89 = New DataDynamics.ActiveReports.Label
        Me.Label90 = New DataDynamics.ActiveReports.Label
        Me.Label91 = New DataDynamics.ActiveReports.Label
        Me.Label92 = New DataDynamics.ActiveReports.Label
        Me.Label93 = New DataDynamics.ActiveReports.Label
        Me.Label94 = New DataDynamics.ActiveReports.Label
        Me.Label95 = New DataDynamics.ActiveReports.Label
        Me.Label96 = New DataDynamics.ActiveReports.Label
        Me.Label97 = New DataDynamics.ActiveReports.Label
        Me.Label98 = New DataDynamics.ActiveReports.Label
        Me.Label99 = New DataDynamics.ActiveReports.Label
        Me.Label100 = New DataDynamics.ActiveReports.Label
        Me.Label101 = New DataDynamics.ActiveReports.Label
        Me.Label102 = New DataDynamics.ActiveReports.Label
        Me.Label103 = New DataDynamics.ActiveReports.Label
        Me.Label104 = New DataDynamics.ActiveReports.Label
        Me.Label106 = New DataDynamics.ActiveReports.Label
        Me.Label108 = New DataDynamics.ActiveReports.Label
        Me.Label109 = New DataDynamics.ActiveReports.Label
        Me.Label110 = New DataDynamics.ActiveReports.Label
        Me.Label111 = New DataDynamics.ActiveReports.Label
        Me.Label113 = New DataDynamics.ActiveReports.Label
        Me.Label114 = New DataDynamics.ActiveReports.Label
        Me.Label115 = New DataDynamics.ActiveReports.Label
        Me.Label116 = New DataDynamics.ActiveReports.Label
        Me.Label117 = New DataDynamics.ActiveReports.Label
        Me.Label118 = New DataDynamics.ActiveReports.Label
        Me.Label119 = New DataDynamics.ActiveReports.Label
        Me.Label120 = New DataDynamics.ActiveReports.Label
        Me.Label121 = New DataDynamics.ActiveReports.Label
        Me.Label122 = New DataDynamics.ActiveReports.Label
        Me.Label123 = New DataDynamics.ActiveReports.Label
        Me.Label124 = New DataDynamics.ActiveReports.Label
        Me.Label127 = New DataDynamics.ActiveReports.Label
        Me.Label128 = New DataDynamics.ActiveReports.Label
        Me.Label129 = New DataDynamics.ActiveReports.Label
        Me.Label107 = New DataDynamics.ActiveReports.Label
        Me.PageHeader = New DataDynamics.ActiveReports.PageHeader
        Me.Label = New DataDynamics.ActiveReports.Label
        Me.Label1 = New DataDynamics.ActiveReports.Label
        Me.Label2 = New DataDynamics.ActiveReports.Label
        Me.Label3 = New DataDynamics.ActiveReports.Label
        Me.Label4 = New DataDynamics.ActiveReports.Label
        Me.lblDireccion = New DataDynamics.ActiveReports.Label
        Me.PageFooter = New DataDynamics.ActiveReports.PageFooter
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label20, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label22, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label23, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label27, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label28, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label29, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label30, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label31, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label32, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label33, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label34, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label35, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label36, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label37, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label38, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label39, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label40, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label41, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label42, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label43, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label44, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label45, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label46, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label47, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label48, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label49, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label50, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label51, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label52, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label53, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label54, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label55, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label56, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label57, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label58, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label59, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label60, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label61, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label62, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label63, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label64, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label65, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label66, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label67, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label68, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label69, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label70, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label71, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label72, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label73, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label74, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label75, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label76, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label77, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label78, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label79, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label80, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label81, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label82, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label83, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label84, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label85, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label86, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label87, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label88, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label89, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label90, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label91, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label92, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label93, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label94, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label95, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label96, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label97, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label98, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label99, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label100, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label101, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label102, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label103, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label104, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label106, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label108, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label109, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label110, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label111, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label113, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label114, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label115, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label116, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label117, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label118, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label119, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label120, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label121, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label122, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label123, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label124, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label127, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label128, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label129, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label107, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblDireccion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.ColumnSpacing = 0.0!
        Me.Detail.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label5, Me.Label6, Me.Label7, Me.Label8, Me.Label9, Me.Label10, Me.Label11, Me.Label12, Me.Label13, Me.Label14, Me.Label15, Me.Label16, Me.Label17, Me.Label18, Me.Label19, Me.Label20, Me.Label21, Me.Label22, Me.Label23, Me.Label24, Me.Label25, Me.Label26, Me.Label27, Me.Label28, Me.Label29, Me.Label30, Me.Label31, Me.Label32, Me.Label33, Me.Label34, Me.Label35, Me.Label36, Me.Label37, Me.Label38, Me.Label39, Me.Label40, Me.Label41, Me.Label42, Me.Label43, Me.Label44, Me.Label45, Me.Label46, Me.Label47, Me.Label48, Me.Label49, Me.Label50, Me.Label51, Me.Label52, Me.Label53, Me.Label54, Me.Label55, Me.Label56, Me.Label57, Me.Label58, Me.Label59, Me.Label60, Me.Label61, Me.Label62, Me.Label63, Me.Label64, Me.Label65, Me.Label66, Me.Label67, Me.Label68, Me.Label69, Me.Label70, Me.Label71, Me.Label72, Me.Label73, Me.Label74, Me.Label75, Me.Label76, Me.Label77, Me.Label78, Me.Label79, Me.Label80, Me.Label81, Me.Label82, Me.Label83, Me.Label84, Me.Label85, Me.Label86, Me.Label87, Me.Label88, Me.Label89, Me.Label90, Me.Label91, Me.Label92, Me.Label93, Me.Label94, Me.Label95, Me.Label96, Me.Label97, Me.Label98, Me.Label99, Me.Label100, Me.Label101, Me.Label102, Me.Label103, Me.Label104, Me.Label106, Me.Label108, Me.Label109, Me.Label110, Me.Label111, Me.Label113, Me.Label114, Me.Label115, Me.Label116, Me.Label117, Me.Label118, Me.Label119, Me.Label120, Me.Label121, Me.Label122, Me.Label123, Me.Label124, Me.Label127, Me.Label128, Me.Label129})
        Me.Detail.Height = 4.40625!
        Me.Detail.Name = "Detail"
        '
        'Label5
        '
        Me.Label5.Border.BottomColor = System.Drawing.Color.Black
        Me.Label5.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label5.Border.LeftColor = System.Drawing.Color.Black
        Me.Label5.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label5.Border.RightColor = System.Drawing.Color.Black
        Me.Label5.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label5.Border.TopColor = System.Drawing.Color.Black
        Me.Label5.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label5.Height = 0.188!
        Me.Label5.HyperLink = Nothing
        Me.Label5.Left = 0.4895833!
        Me.Label5.Name = "Label5"
        Me.Label5.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label5.Text = ""
        Me.Label5.Top = 0.0625!
        Me.Label5.Width = 0.563!
        '
        'Label6
        '
        Me.Label6.Border.BottomColor = System.Drawing.Color.Black
        Me.Label6.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label6.Border.LeftColor = System.Drawing.Color.Black
        Me.Label6.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label6.Border.RightColor = System.Drawing.Color.Black
        Me.Label6.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label6.Border.TopColor = System.Drawing.Color.Black
        Me.Label6.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label6.Height = 0.188!
        Me.Label6.HyperLink = Nothing
        Me.Label6.Left = 1.375!
        Me.Label6.Name = "Label6"
        Me.Label6.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label6.Text = ""
        Me.Label6.Top = 0.0625!
        Me.Label6.Width = 0.5625!
        '
        'Label7
        '
        Me.Label7.Border.BottomColor = System.Drawing.Color.Black
        Me.Label7.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label7.Border.LeftColor = System.Drawing.Color.Black
        Me.Label7.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label7.Border.RightColor = System.Drawing.Color.Black
        Me.Label7.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label7.Border.TopColor = System.Drawing.Color.Black
        Me.Label7.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label7.Height = 0.1875!
        Me.Label7.HyperLink = Nothing
        Me.Label7.Left = 2.0!
        Me.Label7.Name = "Label7"
        Me.Label7.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label7.Text = ""
        Me.Label7.Top = 0.0625!
        Me.Label7.Width = 0.75!
        '
        'Label8
        '
        Me.Label8.Border.BottomColor = System.Drawing.Color.Black
        Me.Label8.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label8.Border.LeftColor = System.Drawing.Color.Black
        Me.Label8.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label8.Border.RightColor = System.Drawing.Color.Black
        Me.Label8.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label8.Border.TopColor = System.Drawing.Color.Black
        Me.Label8.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label8.Height = 0.1875!
        Me.Label8.HyperLink = Nothing
        Me.Label8.Left = 2.75!
        Me.Label8.Name = "Label8"
        Me.Label8.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label8.Text = ""
        Me.Label8.Top = 0.0625!
        Me.Label8.Width = 2.875!
        '
        'Label9
        '
        Me.Label9.Border.BottomColor = System.Drawing.Color.Black
        Me.Label9.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label9.Border.LeftColor = System.Drawing.Color.Black
        Me.Label9.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label9.Border.RightColor = System.Drawing.Color.Black
        Me.Label9.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label9.Border.TopColor = System.Drawing.Color.Black
        Me.Label9.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label9.Height = 0.1875!
        Me.Label9.HyperLink = Nothing
        Me.Label9.Left = 5.5625!
        Me.Label9.Name = "Label9"
        Me.Label9.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label9.Text = ""
        Me.Label9.Top = 0.0625!
        Me.Label9.Visible = False
        Me.Label9.Width = 0.0625!
        '
        'Label10
        '
        Me.Label10.Border.BottomColor = System.Drawing.Color.Black
        Me.Label10.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label10.Border.LeftColor = System.Drawing.Color.Black
        Me.Label10.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label10.Border.RightColor = System.Drawing.Color.Black
        Me.Label10.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label10.Border.TopColor = System.Drawing.Color.Black
        Me.Label10.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label10.Height = 0.1875!
        Me.Label10.HyperLink = Nothing
        Me.Label10.Left = 5.8125!
        Me.Label10.Name = "Label10"
        Me.Label10.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label10.Text = ""
        Me.Label10.Top = 0.0625!
        Me.Label10.Width = 0.875!
        '
        'Label11
        '
        Me.Label11.Border.BottomColor = System.Drawing.Color.Black
        Me.Label11.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label11.Border.LeftColor = System.Drawing.Color.Black
        Me.Label11.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label11.Border.RightColor = System.Drawing.Color.Black
        Me.Label11.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label11.Border.TopColor = System.Drawing.Color.Black
        Me.Label11.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label11.Height = 0.1875!
        Me.Label11.HyperLink = Nothing
        Me.Label11.Left = 6.75!
        Me.Label11.Name = "Label11"
        Me.Label11.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label11.Text = ""
        Me.Label11.Top = 0.0625!
        Me.Label11.Width = 0.875!
        '
        'Label12
        '
        Me.Label12.Border.BottomColor = System.Drawing.Color.Black
        Me.Label12.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label12.Border.LeftColor = System.Drawing.Color.Black
        Me.Label12.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label12.Border.RightColor = System.Drawing.Color.Black
        Me.Label12.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label12.Border.TopColor = System.Drawing.Color.Black
        Me.Label12.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label12.Height = 0.188!
        Me.Label12.HyperLink = Nothing
        Me.Label12.Left = 0.4895833!
        Me.Label12.Name = "Label12"
        Me.Label12.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label12.Text = ""
        Me.Label12.Top = 0.25!
        Me.Label12.Width = 0.5625!
        '
        'Label13
        '
        Me.Label13.Border.BottomColor = System.Drawing.Color.Black
        Me.Label13.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label13.Border.LeftColor = System.Drawing.Color.Black
        Me.Label13.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label13.Border.RightColor = System.Drawing.Color.Black
        Me.Label13.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label13.Border.TopColor = System.Drawing.Color.Black
        Me.Label13.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label13.Height = 0.188!
        Me.Label13.HyperLink = Nothing
        Me.Label13.Left = 1.375!
        Me.Label13.Name = "Label13"
        Me.Label13.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label13.Text = ""
        Me.Label13.Top = 0.25!
        Me.Label13.Width = 0.5625!
        '
        'Label14
        '
        Me.Label14.Border.BottomColor = System.Drawing.Color.Black
        Me.Label14.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label14.Border.LeftColor = System.Drawing.Color.Black
        Me.Label14.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label14.Border.RightColor = System.Drawing.Color.Black
        Me.Label14.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label14.Border.TopColor = System.Drawing.Color.Black
        Me.Label14.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label14.Height = 0.1875!
        Me.Label14.HyperLink = Nothing
        Me.Label14.Left = 2.0!
        Me.Label14.Name = "Label14"
        Me.Label14.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label14.Text = ""
        Me.Label14.Top = 0.25!
        Me.Label14.Width = 0.75!
        '
        'Label15
        '
        Me.Label15.Border.BottomColor = System.Drawing.Color.Black
        Me.Label15.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label15.Border.LeftColor = System.Drawing.Color.Black
        Me.Label15.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label15.Border.RightColor = System.Drawing.Color.Black
        Me.Label15.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label15.Border.TopColor = System.Drawing.Color.Black
        Me.Label15.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label15.Height = 0.1875!
        Me.Label15.HyperLink = Nothing
        Me.Label15.Left = 2.75!
        Me.Label15.Name = "Label15"
        Me.Label15.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label15.Text = ""
        Me.Label15.Top = 0.25!
        Me.Label15.Width = 2.875!
        '
        'Label16
        '
        Me.Label16.Border.BottomColor = System.Drawing.Color.Black
        Me.Label16.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label16.Border.LeftColor = System.Drawing.Color.Black
        Me.Label16.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label16.Border.RightColor = System.Drawing.Color.Black
        Me.Label16.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label16.Border.TopColor = System.Drawing.Color.Black
        Me.Label16.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label16.Height = 0.1875!
        Me.Label16.HyperLink = Nothing
        Me.Label16.Left = 5.5625!
        Me.Label16.Name = "Label16"
        Me.Label16.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label16.Text = ""
        Me.Label16.Top = 0.25!
        Me.Label16.Visible = False
        Me.Label16.Width = 0.0625!
        '
        'Label17
        '
        Me.Label17.Border.BottomColor = System.Drawing.Color.Black
        Me.Label17.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label17.Border.LeftColor = System.Drawing.Color.Black
        Me.Label17.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label17.Border.RightColor = System.Drawing.Color.Black
        Me.Label17.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label17.Border.TopColor = System.Drawing.Color.Black
        Me.Label17.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label17.Height = 0.188!
        Me.Label17.HyperLink = Nothing
        Me.Label17.Left = 5.8125!
        Me.Label17.Name = "Label17"
        Me.Label17.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label17.Text = ""
        Me.Label17.Top = 0.25!
        Me.Label17.Width = 0.875!
        '
        'Label18
        '
        Me.Label18.Border.BottomColor = System.Drawing.Color.Black
        Me.Label18.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label18.Border.LeftColor = System.Drawing.Color.Black
        Me.Label18.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label18.Border.RightColor = System.Drawing.Color.Black
        Me.Label18.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label18.Border.TopColor = System.Drawing.Color.Black
        Me.Label18.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label18.Height = 0.1875!
        Me.Label18.HyperLink = Nothing
        Me.Label18.Left = 6.75!
        Me.Label18.Name = "Label18"
        Me.Label18.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label18.Text = ""
        Me.Label18.Top = 0.25!
        Me.Label18.Width = 0.875!
        '
        'Label19
        '
        Me.Label19.Border.BottomColor = System.Drawing.Color.Black
        Me.Label19.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label19.Border.LeftColor = System.Drawing.Color.Black
        Me.Label19.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label19.Border.RightColor = System.Drawing.Color.Black
        Me.Label19.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label19.Border.TopColor = System.Drawing.Color.Black
        Me.Label19.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label19.Height = 0.188!
        Me.Label19.HyperLink = Nothing
        Me.Label19.Left = 0.4895833!
        Me.Label19.Name = "Label19"
        Me.Label19.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label19.Text = ""
        Me.Label19.Top = 0.4375!
        Me.Label19.Width = 0.5625!
        '
        'Label20
        '
        Me.Label20.Border.BottomColor = System.Drawing.Color.Black
        Me.Label20.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label20.Border.LeftColor = System.Drawing.Color.Black
        Me.Label20.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label20.Border.RightColor = System.Drawing.Color.Black
        Me.Label20.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label20.Border.TopColor = System.Drawing.Color.Black
        Me.Label20.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label20.Height = 0.188!
        Me.Label20.HyperLink = Nothing
        Me.Label20.Left = 1.375!
        Me.Label20.Name = "Label20"
        Me.Label20.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label20.Text = ""
        Me.Label20.Top = 0.4375!
        Me.Label20.Width = 0.5625!
        '
        'Label21
        '
        Me.Label21.Border.BottomColor = System.Drawing.Color.Black
        Me.Label21.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label21.Border.LeftColor = System.Drawing.Color.Black
        Me.Label21.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label21.Border.RightColor = System.Drawing.Color.Black
        Me.Label21.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label21.Border.TopColor = System.Drawing.Color.Black
        Me.Label21.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label21.Height = 0.1875!
        Me.Label21.HyperLink = Nothing
        Me.Label21.Left = 2.0!
        Me.Label21.Name = "Label21"
        Me.Label21.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label21.Text = ""
        Me.Label21.Top = 0.4375!
        Me.Label21.Width = 0.75!
        '
        'Label22
        '
        Me.Label22.Border.BottomColor = System.Drawing.Color.Black
        Me.Label22.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label22.Border.LeftColor = System.Drawing.Color.Black
        Me.Label22.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label22.Border.RightColor = System.Drawing.Color.Black
        Me.Label22.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label22.Border.TopColor = System.Drawing.Color.Black
        Me.Label22.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label22.Height = 0.1875!
        Me.Label22.HyperLink = Nothing
        Me.Label22.Left = 2.75!
        Me.Label22.Name = "Label22"
        Me.Label22.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label22.Text = ""
        Me.Label22.Top = 0.4375!
        Me.Label22.Width = 2.875!
        '
        'Label23
        '
        Me.Label23.Border.BottomColor = System.Drawing.Color.Black
        Me.Label23.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label23.Border.LeftColor = System.Drawing.Color.Black
        Me.Label23.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label23.Border.RightColor = System.Drawing.Color.Black
        Me.Label23.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label23.Border.TopColor = System.Drawing.Color.Black
        Me.Label23.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label23.Height = 0.1875!
        Me.Label23.HyperLink = Nothing
        Me.Label23.Left = 5.5625!
        Me.Label23.Name = "Label23"
        Me.Label23.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label23.Text = ""
        Me.Label23.Top = 0.4375!
        Me.Label23.Visible = False
        Me.Label23.Width = 0.0625!
        '
        'Label24
        '
        Me.Label24.Border.BottomColor = System.Drawing.Color.Black
        Me.Label24.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label24.Border.LeftColor = System.Drawing.Color.Black
        Me.Label24.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label24.Border.RightColor = System.Drawing.Color.Black
        Me.Label24.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label24.Border.TopColor = System.Drawing.Color.Black
        Me.Label24.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label24.Height = 0.188!
        Me.Label24.HyperLink = Nothing
        Me.Label24.Left = 5.8125!
        Me.Label24.Name = "Label24"
        Me.Label24.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label24.Text = ""
        Me.Label24.Top = 0.4375!
        Me.Label24.Width = 0.875!
        '
        'Label25
        '
        Me.Label25.Border.BottomColor = System.Drawing.Color.Black
        Me.Label25.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label25.Border.LeftColor = System.Drawing.Color.Black
        Me.Label25.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label25.Border.RightColor = System.Drawing.Color.Black
        Me.Label25.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label25.Border.TopColor = System.Drawing.Color.Black
        Me.Label25.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label25.Height = 0.1875!
        Me.Label25.HyperLink = Nothing
        Me.Label25.Left = 6.75!
        Me.Label25.Name = "Label25"
        Me.Label25.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label25.Text = ""
        Me.Label25.Top = 0.4375!
        Me.Label25.Width = 0.875!
        '
        'Label26
        '
        Me.Label26.Border.BottomColor = System.Drawing.Color.Black
        Me.Label26.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label26.Border.LeftColor = System.Drawing.Color.Black
        Me.Label26.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label26.Border.RightColor = System.Drawing.Color.Black
        Me.Label26.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label26.Border.TopColor = System.Drawing.Color.Black
        Me.Label26.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label26.Height = 0.188!
        Me.Label26.HyperLink = Nothing
        Me.Label26.Left = 0.4895833!
        Me.Label26.Name = "Label26"
        Me.Label26.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label26.Text = ""
        Me.Label26.Top = 0.625!
        Me.Label26.Width = 0.5625!
        '
        'Label27
        '
        Me.Label27.Border.BottomColor = System.Drawing.Color.Black
        Me.Label27.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label27.Border.LeftColor = System.Drawing.Color.Black
        Me.Label27.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label27.Border.RightColor = System.Drawing.Color.Black
        Me.Label27.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label27.Border.TopColor = System.Drawing.Color.Black
        Me.Label27.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label27.Height = 0.188!
        Me.Label27.HyperLink = Nothing
        Me.Label27.Left = 1.375!
        Me.Label27.Name = "Label27"
        Me.Label27.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label27.Text = ""
        Me.Label27.Top = 0.625!
        Me.Label27.Width = 0.5625!
        '
        'Label28
        '
        Me.Label28.Border.BottomColor = System.Drawing.Color.Black
        Me.Label28.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label28.Border.LeftColor = System.Drawing.Color.Black
        Me.Label28.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label28.Border.RightColor = System.Drawing.Color.Black
        Me.Label28.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label28.Border.TopColor = System.Drawing.Color.Black
        Me.Label28.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label28.Height = 0.1875!
        Me.Label28.HyperLink = Nothing
        Me.Label28.Left = 2.0!
        Me.Label28.Name = "Label28"
        Me.Label28.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label28.Text = ""
        Me.Label28.Top = 0.625!
        Me.Label28.Width = 0.75!
        '
        'Label29
        '
        Me.Label29.Border.BottomColor = System.Drawing.Color.Black
        Me.Label29.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label29.Border.LeftColor = System.Drawing.Color.Black
        Me.Label29.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label29.Border.RightColor = System.Drawing.Color.Black
        Me.Label29.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label29.Border.TopColor = System.Drawing.Color.Black
        Me.Label29.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label29.Height = 0.1875!
        Me.Label29.HyperLink = Nothing
        Me.Label29.Left = 2.75!
        Me.Label29.Name = "Label29"
        Me.Label29.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label29.Text = ""
        Me.Label29.Top = 0.625!
        Me.Label29.Width = 2.875!
        '
        'Label30
        '
        Me.Label30.Border.BottomColor = System.Drawing.Color.Black
        Me.Label30.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label30.Border.LeftColor = System.Drawing.Color.Black
        Me.Label30.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label30.Border.RightColor = System.Drawing.Color.Black
        Me.Label30.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label30.Border.TopColor = System.Drawing.Color.Black
        Me.Label30.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label30.Height = 0.1875!
        Me.Label30.HyperLink = Nothing
        Me.Label30.Left = 5.5625!
        Me.Label30.Name = "Label30"
        Me.Label30.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label30.Text = ""
        Me.Label30.Top = 0.625!
        Me.Label30.Visible = False
        Me.Label30.Width = 0.0625!
        '
        'Label31
        '
        Me.Label31.Border.BottomColor = System.Drawing.Color.Black
        Me.Label31.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label31.Border.LeftColor = System.Drawing.Color.Black
        Me.Label31.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label31.Border.RightColor = System.Drawing.Color.Black
        Me.Label31.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label31.Border.TopColor = System.Drawing.Color.Black
        Me.Label31.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label31.Height = 0.188!
        Me.Label31.HyperLink = Nothing
        Me.Label31.Left = 5.8125!
        Me.Label31.Name = "Label31"
        Me.Label31.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label31.Text = ""
        Me.Label31.Top = 0.625!
        Me.Label31.Width = 0.875!
        '
        'Label32
        '
        Me.Label32.Border.BottomColor = System.Drawing.Color.Black
        Me.Label32.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label32.Border.LeftColor = System.Drawing.Color.Black
        Me.Label32.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label32.Border.RightColor = System.Drawing.Color.Black
        Me.Label32.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label32.Border.TopColor = System.Drawing.Color.Black
        Me.Label32.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label32.Height = 0.1875!
        Me.Label32.HyperLink = Nothing
        Me.Label32.Left = 6.75!
        Me.Label32.Name = "Label32"
        Me.Label32.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label32.Text = ""
        Me.Label32.Top = 0.625!
        Me.Label32.Width = 0.875!
        '
        'Label33
        '
        Me.Label33.Border.BottomColor = System.Drawing.Color.Black
        Me.Label33.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label33.Border.LeftColor = System.Drawing.Color.Black
        Me.Label33.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label33.Border.RightColor = System.Drawing.Color.Black
        Me.Label33.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label33.Border.TopColor = System.Drawing.Color.Black
        Me.Label33.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label33.Height = 0.188!
        Me.Label33.HyperLink = Nothing
        Me.Label33.Left = 0.4895833!
        Me.Label33.Name = "Label33"
        Me.Label33.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label33.Text = ""
        Me.Label33.Top = 0.8125!
        Me.Label33.Width = 0.5625!
        '
        'Label34
        '
        Me.Label34.Border.BottomColor = System.Drawing.Color.Black
        Me.Label34.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label34.Border.LeftColor = System.Drawing.Color.Black
        Me.Label34.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label34.Border.RightColor = System.Drawing.Color.Black
        Me.Label34.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label34.Border.TopColor = System.Drawing.Color.Black
        Me.Label34.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label34.Height = 0.188!
        Me.Label34.HyperLink = Nothing
        Me.Label34.Left = 1.375!
        Me.Label34.Name = "Label34"
        Me.Label34.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label34.Text = ""
        Me.Label34.Top = 0.8125!
        Me.Label34.Width = 0.5625!
        '
        'Label35
        '
        Me.Label35.Border.BottomColor = System.Drawing.Color.Black
        Me.Label35.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label35.Border.LeftColor = System.Drawing.Color.Black
        Me.Label35.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label35.Border.RightColor = System.Drawing.Color.Black
        Me.Label35.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label35.Border.TopColor = System.Drawing.Color.Black
        Me.Label35.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label35.Height = 0.1875!
        Me.Label35.HyperLink = Nothing
        Me.Label35.Left = 2.0!
        Me.Label35.Name = "Label35"
        Me.Label35.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label35.Text = ""
        Me.Label35.Top = 0.8125!
        Me.Label35.Width = 0.75!
        '
        'Label36
        '
        Me.Label36.Border.BottomColor = System.Drawing.Color.Black
        Me.Label36.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label36.Border.LeftColor = System.Drawing.Color.Black
        Me.Label36.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label36.Border.RightColor = System.Drawing.Color.Black
        Me.Label36.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label36.Border.TopColor = System.Drawing.Color.Black
        Me.Label36.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label36.Height = 0.1875!
        Me.Label36.HyperLink = Nothing
        Me.Label36.Left = 2.75!
        Me.Label36.Name = "Label36"
        Me.Label36.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label36.Text = ""
        Me.Label36.Top = 0.8125!
        Me.Label36.Width = 2.875!
        '
        'Label37
        '
        Me.Label37.Border.BottomColor = System.Drawing.Color.Black
        Me.Label37.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label37.Border.LeftColor = System.Drawing.Color.Black
        Me.Label37.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label37.Border.RightColor = System.Drawing.Color.Black
        Me.Label37.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label37.Border.TopColor = System.Drawing.Color.Black
        Me.Label37.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label37.Height = 0.1875!
        Me.Label37.HyperLink = Nothing
        Me.Label37.Left = 5.5625!
        Me.Label37.Name = "Label37"
        Me.Label37.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label37.Text = ""
        Me.Label37.Top = 0.8125!
        Me.Label37.Visible = False
        Me.Label37.Width = 0.0625!
        '
        'Label38
        '
        Me.Label38.Border.BottomColor = System.Drawing.Color.Black
        Me.Label38.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label38.Border.LeftColor = System.Drawing.Color.Black
        Me.Label38.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label38.Border.RightColor = System.Drawing.Color.Black
        Me.Label38.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label38.Border.TopColor = System.Drawing.Color.Black
        Me.Label38.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label38.Height = 0.188!
        Me.Label38.HyperLink = Nothing
        Me.Label38.Left = 5.8125!
        Me.Label38.Name = "Label38"
        Me.Label38.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label38.Text = ""
        Me.Label38.Top = 0.8125!
        Me.Label38.Width = 0.875!
        '
        'Label39
        '
        Me.Label39.Border.BottomColor = System.Drawing.Color.Black
        Me.Label39.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label39.Border.LeftColor = System.Drawing.Color.Black
        Me.Label39.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label39.Border.RightColor = System.Drawing.Color.Black
        Me.Label39.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label39.Border.TopColor = System.Drawing.Color.Black
        Me.Label39.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label39.Height = 0.1875!
        Me.Label39.HyperLink = Nothing
        Me.Label39.Left = 6.75!
        Me.Label39.Name = "Label39"
        Me.Label39.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label39.Text = ""
        Me.Label39.Top = 0.8125!
        Me.Label39.Width = 0.875!
        '
        'Label40
        '
        Me.Label40.Border.BottomColor = System.Drawing.Color.Black
        Me.Label40.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label40.Border.LeftColor = System.Drawing.Color.Black
        Me.Label40.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label40.Border.RightColor = System.Drawing.Color.Black
        Me.Label40.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label40.Border.TopColor = System.Drawing.Color.Black
        Me.Label40.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label40.Height = 0.188!
        Me.Label40.HyperLink = Nothing
        Me.Label40.Left = 0.4895833!
        Me.Label40.Name = "Label40"
        Me.Label40.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label40.Text = ""
        Me.Label40.Top = 1.0!
        Me.Label40.Width = 0.5625!
        '
        'Label41
        '
        Me.Label41.Border.BottomColor = System.Drawing.Color.Black
        Me.Label41.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label41.Border.LeftColor = System.Drawing.Color.Black
        Me.Label41.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label41.Border.RightColor = System.Drawing.Color.Black
        Me.Label41.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label41.Border.TopColor = System.Drawing.Color.Black
        Me.Label41.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label41.Height = 0.188!
        Me.Label41.HyperLink = Nothing
        Me.Label41.Left = 1.375!
        Me.Label41.Name = "Label41"
        Me.Label41.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label41.Text = ""
        Me.Label41.Top = 1.0!
        Me.Label41.Width = 0.5625!
        '
        'Label42
        '
        Me.Label42.Border.BottomColor = System.Drawing.Color.Black
        Me.Label42.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label42.Border.LeftColor = System.Drawing.Color.Black
        Me.Label42.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label42.Border.RightColor = System.Drawing.Color.Black
        Me.Label42.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label42.Border.TopColor = System.Drawing.Color.Black
        Me.Label42.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label42.Height = 0.1875!
        Me.Label42.HyperLink = Nothing
        Me.Label42.Left = 2.0!
        Me.Label42.Name = "Label42"
        Me.Label42.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label42.Text = ""
        Me.Label42.Top = 1.0!
        Me.Label42.Width = 0.75!
        '
        'Label43
        '
        Me.Label43.Border.BottomColor = System.Drawing.Color.Black
        Me.Label43.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label43.Border.LeftColor = System.Drawing.Color.Black
        Me.Label43.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label43.Border.RightColor = System.Drawing.Color.Black
        Me.Label43.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label43.Border.TopColor = System.Drawing.Color.Black
        Me.Label43.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label43.Height = 0.1875!
        Me.Label43.HyperLink = Nothing
        Me.Label43.Left = 2.75!
        Me.Label43.Name = "Label43"
        Me.Label43.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label43.Text = ""
        Me.Label43.Top = 1.0!
        Me.Label43.Width = 2.875!
        '
        'Label44
        '
        Me.Label44.Border.BottomColor = System.Drawing.Color.Black
        Me.Label44.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label44.Border.LeftColor = System.Drawing.Color.Black
        Me.Label44.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label44.Border.RightColor = System.Drawing.Color.Black
        Me.Label44.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label44.Border.TopColor = System.Drawing.Color.Black
        Me.Label44.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label44.Height = 0.1875!
        Me.Label44.HyperLink = Nothing
        Me.Label44.Left = 5.5625!
        Me.Label44.Name = "Label44"
        Me.Label44.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label44.Text = ""
        Me.Label44.Top = 1.0!
        Me.Label44.Visible = False
        Me.Label44.Width = 0.0625!
        '
        'Label45
        '
        Me.Label45.Border.BottomColor = System.Drawing.Color.Black
        Me.Label45.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label45.Border.LeftColor = System.Drawing.Color.Black
        Me.Label45.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label45.Border.RightColor = System.Drawing.Color.Black
        Me.Label45.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label45.Border.TopColor = System.Drawing.Color.Black
        Me.Label45.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label45.Height = 0.188!
        Me.Label45.HyperLink = Nothing
        Me.Label45.Left = 5.8125!
        Me.Label45.Name = "Label45"
        Me.Label45.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label45.Text = ""
        Me.Label45.Top = 1.0!
        Me.Label45.Width = 0.875!
        '
        'Label46
        '
        Me.Label46.Border.BottomColor = System.Drawing.Color.Black
        Me.Label46.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label46.Border.LeftColor = System.Drawing.Color.Black
        Me.Label46.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label46.Border.RightColor = System.Drawing.Color.Black
        Me.Label46.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label46.Border.TopColor = System.Drawing.Color.Black
        Me.Label46.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label46.Height = 0.1875!
        Me.Label46.HyperLink = Nothing
        Me.Label46.Left = 6.75!
        Me.Label46.Name = "Label46"
        Me.Label46.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label46.Text = ""
        Me.Label46.Top = 1.0!
        Me.Label46.Width = 0.875!
        '
        'Label47
        '
        Me.Label47.Border.BottomColor = System.Drawing.Color.Black
        Me.Label47.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label47.Border.LeftColor = System.Drawing.Color.Black
        Me.Label47.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label47.Border.RightColor = System.Drawing.Color.Black
        Me.Label47.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label47.Border.TopColor = System.Drawing.Color.Black
        Me.Label47.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label47.Height = 0.188!
        Me.Label47.HyperLink = Nothing
        Me.Label47.Left = 0.4895833!
        Me.Label47.Name = "Label47"
        Me.Label47.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label47.Text = ""
        Me.Label47.Top = 1.1875!
        Me.Label47.Width = 0.5625!
        '
        'Label48
        '
        Me.Label48.Border.BottomColor = System.Drawing.Color.Black
        Me.Label48.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label48.Border.LeftColor = System.Drawing.Color.Black
        Me.Label48.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label48.Border.RightColor = System.Drawing.Color.Black
        Me.Label48.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label48.Border.TopColor = System.Drawing.Color.Black
        Me.Label48.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label48.Height = 0.188!
        Me.Label48.HyperLink = Nothing
        Me.Label48.Left = 1.375!
        Me.Label48.Name = "Label48"
        Me.Label48.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label48.Text = ""
        Me.Label48.Top = 1.1875!
        Me.Label48.Width = 0.5625!
        '
        'Label49
        '
        Me.Label49.Border.BottomColor = System.Drawing.Color.Black
        Me.Label49.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label49.Border.LeftColor = System.Drawing.Color.Black
        Me.Label49.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label49.Border.RightColor = System.Drawing.Color.Black
        Me.Label49.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label49.Border.TopColor = System.Drawing.Color.Black
        Me.Label49.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label49.Height = 0.1875!
        Me.Label49.HyperLink = Nothing
        Me.Label49.Left = 2.0!
        Me.Label49.Name = "Label49"
        Me.Label49.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label49.Text = ""
        Me.Label49.Top = 1.1875!
        Me.Label49.Width = 0.75!
        '
        'Label50
        '
        Me.Label50.Border.BottomColor = System.Drawing.Color.Black
        Me.Label50.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label50.Border.LeftColor = System.Drawing.Color.Black
        Me.Label50.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label50.Border.RightColor = System.Drawing.Color.Black
        Me.Label50.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label50.Border.TopColor = System.Drawing.Color.Black
        Me.Label50.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label50.Height = 0.1875!
        Me.Label50.HyperLink = Nothing
        Me.Label50.Left = 2.75!
        Me.Label50.Name = "Label50"
        Me.Label50.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label50.Text = ""
        Me.Label50.Top = 1.1875!
        Me.Label50.Width = 2.875!
        '
        'Label51
        '
        Me.Label51.Border.BottomColor = System.Drawing.Color.Black
        Me.Label51.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label51.Border.LeftColor = System.Drawing.Color.Black
        Me.Label51.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label51.Border.RightColor = System.Drawing.Color.Black
        Me.Label51.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label51.Border.TopColor = System.Drawing.Color.Black
        Me.Label51.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label51.Height = 0.1875!
        Me.Label51.HyperLink = Nothing
        Me.Label51.Left = 5.5625!
        Me.Label51.Name = "Label51"
        Me.Label51.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label51.Text = ""
        Me.Label51.Top = 1.1875!
        Me.Label51.Visible = False
        Me.Label51.Width = 0.0625!
        '
        'Label52
        '
        Me.Label52.Border.BottomColor = System.Drawing.Color.Black
        Me.Label52.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label52.Border.LeftColor = System.Drawing.Color.Black
        Me.Label52.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label52.Border.RightColor = System.Drawing.Color.Black
        Me.Label52.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label52.Border.TopColor = System.Drawing.Color.Black
        Me.Label52.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label52.Height = 0.188!
        Me.Label52.HyperLink = Nothing
        Me.Label52.Left = 5.8125!
        Me.Label52.Name = "Label52"
        Me.Label52.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label52.Text = ""
        Me.Label52.Top = 1.1875!
        Me.Label52.Width = 0.875!
        '
        'Label53
        '
        Me.Label53.Border.BottomColor = System.Drawing.Color.Black
        Me.Label53.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label53.Border.LeftColor = System.Drawing.Color.Black
        Me.Label53.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label53.Border.RightColor = System.Drawing.Color.Black
        Me.Label53.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label53.Border.TopColor = System.Drawing.Color.Black
        Me.Label53.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label53.Height = 0.1875!
        Me.Label53.HyperLink = Nothing
        Me.Label53.Left = 6.75!
        Me.Label53.Name = "Label53"
        Me.Label53.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label53.Text = ""
        Me.Label53.Top = 1.1875!
        Me.Label53.Width = 0.875!
        '
        'Label54
        '
        Me.Label54.Border.BottomColor = System.Drawing.Color.Black
        Me.Label54.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label54.Border.LeftColor = System.Drawing.Color.Black
        Me.Label54.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label54.Border.RightColor = System.Drawing.Color.Black
        Me.Label54.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label54.Border.TopColor = System.Drawing.Color.Black
        Me.Label54.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label54.Height = 0.188!
        Me.Label54.HyperLink = Nothing
        Me.Label54.Left = 0.4895833!
        Me.Label54.Name = "Label54"
        Me.Label54.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label54.Text = ""
        Me.Label54.Top = 1.375!
        Me.Label54.Width = 0.5625!
        '
        'Label55
        '
        Me.Label55.Border.BottomColor = System.Drawing.Color.Black
        Me.Label55.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label55.Border.LeftColor = System.Drawing.Color.Black
        Me.Label55.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label55.Border.RightColor = System.Drawing.Color.Black
        Me.Label55.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label55.Border.TopColor = System.Drawing.Color.Black
        Me.Label55.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label55.Height = 0.188!
        Me.Label55.HyperLink = Nothing
        Me.Label55.Left = 1.375!
        Me.Label55.Name = "Label55"
        Me.Label55.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label55.Text = ""
        Me.Label55.Top = 1.375!
        Me.Label55.Width = 0.5625!
        '
        'Label56
        '
        Me.Label56.Border.BottomColor = System.Drawing.Color.Black
        Me.Label56.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label56.Border.LeftColor = System.Drawing.Color.Black
        Me.Label56.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label56.Border.RightColor = System.Drawing.Color.Black
        Me.Label56.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label56.Border.TopColor = System.Drawing.Color.Black
        Me.Label56.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label56.Height = 0.1875!
        Me.Label56.HyperLink = Nothing
        Me.Label56.Left = 2.0!
        Me.Label56.Name = "Label56"
        Me.Label56.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label56.Text = ""
        Me.Label56.Top = 1.375!
        Me.Label56.Width = 0.75!
        '
        'Label57
        '
        Me.Label57.Border.BottomColor = System.Drawing.Color.Black
        Me.Label57.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label57.Border.LeftColor = System.Drawing.Color.Black
        Me.Label57.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label57.Border.RightColor = System.Drawing.Color.Black
        Me.Label57.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label57.Border.TopColor = System.Drawing.Color.Black
        Me.Label57.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label57.Height = 0.1875!
        Me.Label57.HyperLink = Nothing
        Me.Label57.Left = 2.75!
        Me.Label57.Name = "Label57"
        Me.Label57.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label57.Text = ""
        Me.Label57.Top = 1.375!
        Me.Label57.Width = 2.875!
        '
        'Label58
        '
        Me.Label58.Border.BottomColor = System.Drawing.Color.Black
        Me.Label58.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label58.Border.LeftColor = System.Drawing.Color.Black
        Me.Label58.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label58.Border.RightColor = System.Drawing.Color.Black
        Me.Label58.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label58.Border.TopColor = System.Drawing.Color.Black
        Me.Label58.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label58.Height = 0.1875!
        Me.Label58.HyperLink = Nothing
        Me.Label58.Left = 5.5625!
        Me.Label58.Name = "Label58"
        Me.Label58.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label58.Text = ""
        Me.Label58.Top = 1.375!
        Me.Label58.Visible = False
        Me.Label58.Width = 0.0625!
        '
        'Label59
        '
        Me.Label59.Border.BottomColor = System.Drawing.Color.Black
        Me.Label59.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label59.Border.LeftColor = System.Drawing.Color.Black
        Me.Label59.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label59.Border.RightColor = System.Drawing.Color.Black
        Me.Label59.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label59.Border.TopColor = System.Drawing.Color.Black
        Me.Label59.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label59.Height = 0.188!
        Me.Label59.HyperLink = Nothing
        Me.Label59.Left = 5.8125!
        Me.Label59.Name = "Label59"
        Me.Label59.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label59.Text = ""
        Me.Label59.Top = 1.375!
        Me.Label59.Width = 0.875!
        '
        'Label60
        '
        Me.Label60.Border.BottomColor = System.Drawing.Color.Black
        Me.Label60.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label60.Border.LeftColor = System.Drawing.Color.Black
        Me.Label60.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label60.Border.RightColor = System.Drawing.Color.Black
        Me.Label60.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label60.Border.TopColor = System.Drawing.Color.Black
        Me.Label60.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label60.Height = 0.1875!
        Me.Label60.HyperLink = Nothing
        Me.Label60.Left = 6.75!
        Me.Label60.Name = "Label60"
        Me.Label60.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label60.Text = ""
        Me.Label60.Top = 1.375!
        Me.Label60.Width = 0.875!
        '
        'Label61
        '
        Me.Label61.Border.BottomColor = System.Drawing.Color.Black
        Me.Label61.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label61.Border.LeftColor = System.Drawing.Color.Black
        Me.Label61.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label61.Border.RightColor = System.Drawing.Color.Black
        Me.Label61.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label61.Border.TopColor = System.Drawing.Color.Black
        Me.Label61.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label61.Height = 0.188!
        Me.Label61.HyperLink = Nothing
        Me.Label61.Left = 0.4895833!
        Me.Label61.Name = "Label61"
        Me.Label61.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label61.Text = ""
        Me.Label61.Top = 1.5625!
        Me.Label61.Width = 0.5625!
        '
        'Label62
        '
        Me.Label62.Border.BottomColor = System.Drawing.Color.Black
        Me.Label62.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label62.Border.LeftColor = System.Drawing.Color.Black
        Me.Label62.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label62.Border.RightColor = System.Drawing.Color.Black
        Me.Label62.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label62.Border.TopColor = System.Drawing.Color.Black
        Me.Label62.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label62.Height = 0.188!
        Me.Label62.HyperLink = Nothing
        Me.Label62.Left = 1.375!
        Me.Label62.Name = "Label62"
        Me.Label62.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label62.Text = ""
        Me.Label62.Top = 1.5625!
        Me.Label62.Width = 0.5625!
        '
        'Label63
        '
        Me.Label63.Border.BottomColor = System.Drawing.Color.Black
        Me.Label63.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label63.Border.LeftColor = System.Drawing.Color.Black
        Me.Label63.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label63.Border.RightColor = System.Drawing.Color.Black
        Me.Label63.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label63.Border.TopColor = System.Drawing.Color.Black
        Me.Label63.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label63.Height = 0.1875!
        Me.Label63.HyperLink = Nothing
        Me.Label63.Left = 2.0!
        Me.Label63.Name = "Label63"
        Me.Label63.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label63.Text = ""
        Me.Label63.Top = 1.5625!
        Me.Label63.Width = 0.75!
        '
        'Label64
        '
        Me.Label64.Border.BottomColor = System.Drawing.Color.Black
        Me.Label64.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label64.Border.LeftColor = System.Drawing.Color.Black
        Me.Label64.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label64.Border.RightColor = System.Drawing.Color.Black
        Me.Label64.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label64.Border.TopColor = System.Drawing.Color.Black
        Me.Label64.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label64.Height = 0.1875!
        Me.Label64.HyperLink = Nothing
        Me.Label64.Left = 2.75!
        Me.Label64.Name = "Label64"
        Me.Label64.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label64.Text = ""
        Me.Label64.Top = 1.5625!
        Me.Label64.Width = 2.875!
        '
        'Label65
        '
        Me.Label65.Border.BottomColor = System.Drawing.Color.Black
        Me.Label65.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label65.Border.LeftColor = System.Drawing.Color.Black
        Me.Label65.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label65.Border.RightColor = System.Drawing.Color.Black
        Me.Label65.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label65.Border.TopColor = System.Drawing.Color.Black
        Me.Label65.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label65.Height = 0.1875!
        Me.Label65.HyperLink = Nothing
        Me.Label65.Left = 5.5625!
        Me.Label65.Name = "Label65"
        Me.Label65.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label65.Text = ""
        Me.Label65.Top = 1.5625!
        Me.Label65.Visible = False
        Me.Label65.Width = 0.0625!
        '
        'Label66
        '
        Me.Label66.Border.BottomColor = System.Drawing.Color.Black
        Me.Label66.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label66.Border.LeftColor = System.Drawing.Color.Black
        Me.Label66.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label66.Border.RightColor = System.Drawing.Color.Black
        Me.Label66.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label66.Border.TopColor = System.Drawing.Color.Black
        Me.Label66.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label66.Height = 0.188!
        Me.Label66.HyperLink = Nothing
        Me.Label66.Left = 5.8125!
        Me.Label66.Name = "Label66"
        Me.Label66.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label66.Text = ""
        Me.Label66.Top = 1.5625!
        Me.Label66.Width = 0.875!
        '
        'Label67
        '
        Me.Label67.Border.BottomColor = System.Drawing.Color.Black
        Me.Label67.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label67.Border.LeftColor = System.Drawing.Color.Black
        Me.Label67.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label67.Border.RightColor = System.Drawing.Color.Black
        Me.Label67.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label67.Border.TopColor = System.Drawing.Color.Black
        Me.Label67.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label67.Height = 0.1875!
        Me.Label67.HyperLink = Nothing
        Me.Label67.Left = 6.75!
        Me.Label67.Name = "Label67"
        Me.Label67.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label67.Text = ""
        Me.Label67.Top = 1.5625!
        Me.Label67.Width = 0.875!
        '
        'Label68
        '
        Me.Label68.Border.BottomColor = System.Drawing.Color.Black
        Me.Label68.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label68.Border.LeftColor = System.Drawing.Color.Black
        Me.Label68.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label68.Border.RightColor = System.Drawing.Color.Black
        Me.Label68.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label68.Border.TopColor = System.Drawing.Color.Black
        Me.Label68.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label68.Height = 0.188!
        Me.Label68.HyperLink = Nothing
        Me.Label68.Left = 0.4895833!
        Me.Label68.Name = "Label68"
        Me.Label68.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label68.Text = ""
        Me.Label68.Top = 1.75!
        Me.Label68.Width = 0.5625!
        '
        'Label69
        '
        Me.Label69.Border.BottomColor = System.Drawing.Color.Black
        Me.Label69.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label69.Border.LeftColor = System.Drawing.Color.Black
        Me.Label69.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label69.Border.RightColor = System.Drawing.Color.Black
        Me.Label69.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label69.Border.TopColor = System.Drawing.Color.Black
        Me.Label69.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label69.Height = 0.188!
        Me.Label69.HyperLink = Nothing
        Me.Label69.Left = 1.375!
        Me.Label69.Name = "Label69"
        Me.Label69.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label69.Text = ""
        Me.Label69.Top = 1.75!
        Me.Label69.Width = 0.5625!
        '
        'Label70
        '
        Me.Label70.Border.BottomColor = System.Drawing.Color.Black
        Me.Label70.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label70.Border.LeftColor = System.Drawing.Color.Black
        Me.Label70.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label70.Border.RightColor = System.Drawing.Color.Black
        Me.Label70.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label70.Border.TopColor = System.Drawing.Color.Black
        Me.Label70.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label70.Height = 0.1875!
        Me.Label70.HyperLink = Nothing
        Me.Label70.Left = 2.0!
        Me.Label70.Name = "Label70"
        Me.Label70.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label70.Text = ""
        Me.Label70.Top = 1.75!
        Me.Label70.Width = 0.75!
        '
        'Label71
        '
        Me.Label71.Border.BottomColor = System.Drawing.Color.Black
        Me.Label71.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label71.Border.LeftColor = System.Drawing.Color.Black
        Me.Label71.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label71.Border.RightColor = System.Drawing.Color.Black
        Me.Label71.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label71.Border.TopColor = System.Drawing.Color.Black
        Me.Label71.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label71.Height = 0.1875!
        Me.Label71.HyperLink = Nothing
        Me.Label71.Left = 2.75!
        Me.Label71.Name = "Label71"
        Me.Label71.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label71.Text = ""
        Me.Label71.Top = 1.75!
        Me.Label71.Width = 2.875!
        '
        'Label72
        '
        Me.Label72.Border.BottomColor = System.Drawing.Color.Black
        Me.Label72.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label72.Border.LeftColor = System.Drawing.Color.Black
        Me.Label72.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label72.Border.RightColor = System.Drawing.Color.Black
        Me.Label72.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label72.Border.TopColor = System.Drawing.Color.Black
        Me.Label72.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label72.Height = 0.1875!
        Me.Label72.HyperLink = Nothing
        Me.Label72.Left = 5.5625!
        Me.Label72.Name = "Label72"
        Me.Label72.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label72.Text = ""
        Me.Label72.Top = 1.75!
        Me.Label72.Visible = False
        Me.Label72.Width = 0.0625!
        '
        'Label73
        '
        Me.Label73.Border.BottomColor = System.Drawing.Color.Black
        Me.Label73.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label73.Border.LeftColor = System.Drawing.Color.Black
        Me.Label73.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label73.Border.RightColor = System.Drawing.Color.Black
        Me.Label73.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label73.Border.TopColor = System.Drawing.Color.Black
        Me.Label73.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label73.Height = 0.188!
        Me.Label73.HyperLink = Nothing
        Me.Label73.Left = 5.8125!
        Me.Label73.Name = "Label73"
        Me.Label73.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label73.Text = ""
        Me.Label73.Top = 1.75!
        Me.Label73.Width = 0.875!
        '
        'Label74
        '
        Me.Label74.Border.BottomColor = System.Drawing.Color.Black
        Me.Label74.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label74.Border.LeftColor = System.Drawing.Color.Black
        Me.Label74.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label74.Border.RightColor = System.Drawing.Color.Black
        Me.Label74.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label74.Border.TopColor = System.Drawing.Color.Black
        Me.Label74.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label74.Height = 0.1875!
        Me.Label74.HyperLink = Nothing
        Me.Label74.Left = 6.75!
        Me.Label74.Name = "Label74"
        Me.Label74.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label74.Text = ""
        Me.Label74.Top = 1.75!
        Me.Label74.Width = 0.875!
        '
        'Label75
        '
        Me.Label75.Border.BottomColor = System.Drawing.Color.Black
        Me.Label75.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label75.Border.LeftColor = System.Drawing.Color.Black
        Me.Label75.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label75.Border.RightColor = System.Drawing.Color.Black
        Me.Label75.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label75.Border.TopColor = System.Drawing.Color.Black
        Me.Label75.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label75.Height = 0.188!
        Me.Label75.HyperLink = Nothing
        Me.Label75.Left = 0.4895833!
        Me.Label75.Name = "Label75"
        Me.Label75.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label75.Text = ""
        Me.Label75.Top = 1.9375!
        Me.Label75.Width = 0.5625!
        '
        'Label76
        '
        Me.Label76.Border.BottomColor = System.Drawing.Color.Black
        Me.Label76.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label76.Border.LeftColor = System.Drawing.Color.Black
        Me.Label76.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label76.Border.RightColor = System.Drawing.Color.Black
        Me.Label76.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label76.Border.TopColor = System.Drawing.Color.Black
        Me.Label76.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label76.Height = 0.188!
        Me.Label76.HyperLink = Nothing
        Me.Label76.Left = 1.375!
        Me.Label76.Name = "Label76"
        Me.Label76.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label76.Text = ""
        Me.Label76.Top = 1.9375!
        Me.Label76.Width = 0.5625!
        '
        'Label77
        '
        Me.Label77.Border.BottomColor = System.Drawing.Color.Black
        Me.Label77.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label77.Border.LeftColor = System.Drawing.Color.Black
        Me.Label77.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label77.Border.RightColor = System.Drawing.Color.Black
        Me.Label77.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label77.Border.TopColor = System.Drawing.Color.Black
        Me.Label77.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label77.Height = 0.1875!
        Me.Label77.HyperLink = Nothing
        Me.Label77.Left = 2.0!
        Me.Label77.Name = "Label77"
        Me.Label77.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label77.Text = ""
        Me.Label77.Top = 1.9375!
        Me.Label77.Width = 0.75!
        '
        'Label78
        '
        Me.Label78.Border.BottomColor = System.Drawing.Color.Black
        Me.Label78.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label78.Border.LeftColor = System.Drawing.Color.Black
        Me.Label78.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label78.Border.RightColor = System.Drawing.Color.Black
        Me.Label78.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label78.Border.TopColor = System.Drawing.Color.Black
        Me.Label78.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label78.Height = 0.1875!
        Me.Label78.HyperLink = Nothing
        Me.Label78.Left = 2.75!
        Me.Label78.Name = "Label78"
        Me.Label78.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label78.Text = ""
        Me.Label78.Top = 1.9375!
        Me.Label78.Width = 2.875!
        '
        'Label79
        '
        Me.Label79.Border.BottomColor = System.Drawing.Color.Black
        Me.Label79.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label79.Border.LeftColor = System.Drawing.Color.Black
        Me.Label79.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label79.Border.RightColor = System.Drawing.Color.Black
        Me.Label79.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label79.Border.TopColor = System.Drawing.Color.Black
        Me.Label79.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label79.Height = 0.1875!
        Me.Label79.HyperLink = Nothing
        Me.Label79.Left = 5.5625!
        Me.Label79.Name = "Label79"
        Me.Label79.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label79.Text = ""
        Me.Label79.Top = 1.9375!
        Me.Label79.Visible = False
        Me.Label79.Width = 0.0625!
        '
        'Label80
        '
        Me.Label80.Border.BottomColor = System.Drawing.Color.Black
        Me.Label80.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label80.Border.LeftColor = System.Drawing.Color.Black
        Me.Label80.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label80.Border.RightColor = System.Drawing.Color.Black
        Me.Label80.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label80.Border.TopColor = System.Drawing.Color.Black
        Me.Label80.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label80.Height = 0.188!
        Me.Label80.HyperLink = Nothing
        Me.Label80.Left = 5.8125!
        Me.Label80.Name = "Label80"
        Me.Label80.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label80.Text = ""
        Me.Label80.Top = 1.9375!
        Me.Label80.Width = 0.875!
        '
        'Label81
        '
        Me.Label81.Border.BottomColor = System.Drawing.Color.Black
        Me.Label81.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label81.Border.LeftColor = System.Drawing.Color.Black
        Me.Label81.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label81.Border.RightColor = System.Drawing.Color.Black
        Me.Label81.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label81.Border.TopColor = System.Drawing.Color.Black
        Me.Label81.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label81.Height = 0.1875!
        Me.Label81.HyperLink = Nothing
        Me.Label81.Left = 6.75!
        Me.Label81.Name = "Label81"
        Me.Label81.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label81.Text = ""
        Me.Label81.Top = 1.9375!
        Me.Label81.Width = 0.875!
        '
        'Label82
        '
        Me.Label82.Border.BottomColor = System.Drawing.Color.Black
        Me.Label82.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label82.Border.LeftColor = System.Drawing.Color.Black
        Me.Label82.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label82.Border.RightColor = System.Drawing.Color.Black
        Me.Label82.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label82.Border.TopColor = System.Drawing.Color.Black
        Me.Label82.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label82.Height = 0.188!
        Me.Label82.HyperLink = Nothing
        Me.Label82.Left = 0.4895833!
        Me.Label82.Name = "Label82"
        Me.Label82.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label82.Text = ""
        Me.Label82.Top = 2.125!
        Me.Label82.Width = 0.5625!
        '
        'Label83
        '
        Me.Label83.Border.BottomColor = System.Drawing.Color.Black
        Me.Label83.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label83.Border.LeftColor = System.Drawing.Color.Black
        Me.Label83.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label83.Border.RightColor = System.Drawing.Color.Black
        Me.Label83.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label83.Border.TopColor = System.Drawing.Color.Black
        Me.Label83.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label83.Height = 0.188!
        Me.Label83.HyperLink = Nothing
        Me.Label83.Left = 1.375!
        Me.Label83.Name = "Label83"
        Me.Label83.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label83.Text = ""
        Me.Label83.Top = 2.125!
        Me.Label83.Width = 0.5625!
        '
        'Label84
        '
        Me.Label84.Border.BottomColor = System.Drawing.Color.Black
        Me.Label84.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label84.Border.LeftColor = System.Drawing.Color.Black
        Me.Label84.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label84.Border.RightColor = System.Drawing.Color.Black
        Me.Label84.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label84.Border.TopColor = System.Drawing.Color.Black
        Me.Label84.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label84.Height = 0.1875!
        Me.Label84.HyperLink = Nothing
        Me.Label84.Left = 2.0!
        Me.Label84.Name = "Label84"
        Me.Label84.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label84.Text = ""
        Me.Label84.Top = 2.125!
        Me.Label84.Width = 0.75!
        '
        'Label85
        '
        Me.Label85.Border.BottomColor = System.Drawing.Color.Black
        Me.Label85.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label85.Border.LeftColor = System.Drawing.Color.Black
        Me.Label85.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label85.Border.RightColor = System.Drawing.Color.Black
        Me.Label85.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label85.Border.TopColor = System.Drawing.Color.Black
        Me.Label85.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label85.Height = 0.1875!
        Me.Label85.HyperLink = Nothing
        Me.Label85.Left = 2.75!
        Me.Label85.Name = "Label85"
        Me.Label85.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label85.Text = ""
        Me.Label85.Top = 2.125!
        Me.Label85.Width = 2.875!
        '
        'Label86
        '
        Me.Label86.Border.BottomColor = System.Drawing.Color.Black
        Me.Label86.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label86.Border.LeftColor = System.Drawing.Color.Black
        Me.Label86.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label86.Border.RightColor = System.Drawing.Color.Black
        Me.Label86.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label86.Border.TopColor = System.Drawing.Color.Black
        Me.Label86.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label86.Height = 0.1875!
        Me.Label86.HyperLink = Nothing
        Me.Label86.Left = 5.5625!
        Me.Label86.Name = "Label86"
        Me.Label86.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label86.Text = ""
        Me.Label86.Top = 2.125!
        Me.Label86.Visible = False
        Me.Label86.Width = 0.0625!
        '
        'Label87
        '
        Me.Label87.Border.BottomColor = System.Drawing.Color.Black
        Me.Label87.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label87.Border.LeftColor = System.Drawing.Color.Black
        Me.Label87.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label87.Border.RightColor = System.Drawing.Color.Black
        Me.Label87.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label87.Border.TopColor = System.Drawing.Color.Black
        Me.Label87.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label87.Height = 0.188!
        Me.Label87.HyperLink = Nothing
        Me.Label87.Left = 5.8125!
        Me.Label87.Name = "Label87"
        Me.Label87.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label87.Text = ""
        Me.Label87.Top = 2.125!
        Me.Label87.Width = 0.875!
        '
        'Label88
        '
        Me.Label88.Border.BottomColor = System.Drawing.Color.Black
        Me.Label88.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label88.Border.LeftColor = System.Drawing.Color.Black
        Me.Label88.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label88.Border.RightColor = System.Drawing.Color.Black
        Me.Label88.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label88.Border.TopColor = System.Drawing.Color.Black
        Me.Label88.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label88.Height = 0.1875!
        Me.Label88.HyperLink = Nothing
        Me.Label88.Left = 6.75!
        Me.Label88.Name = "Label88"
        Me.Label88.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label88.Text = ""
        Me.Label88.Top = 2.125!
        Me.Label88.Width = 0.875!
        '
        'Label89
        '
        Me.Label89.Border.BottomColor = System.Drawing.Color.Black
        Me.Label89.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label89.Border.LeftColor = System.Drawing.Color.Black
        Me.Label89.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label89.Border.RightColor = System.Drawing.Color.Black
        Me.Label89.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label89.Border.TopColor = System.Drawing.Color.Black
        Me.Label89.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label89.Height = 0.188!
        Me.Label89.HyperLink = Nothing
        Me.Label89.Left = 0.4895833!
        Me.Label89.Name = "Label89"
        Me.Label89.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label89.Text = ""
        Me.Label89.Top = 2.3125!
        Me.Label89.Width = 0.5625!
        '
        'Label90
        '
        Me.Label90.Border.BottomColor = System.Drawing.Color.Black
        Me.Label90.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label90.Border.LeftColor = System.Drawing.Color.Black
        Me.Label90.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label90.Border.RightColor = System.Drawing.Color.Black
        Me.Label90.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label90.Border.TopColor = System.Drawing.Color.Black
        Me.Label90.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label90.Height = 0.188!
        Me.Label90.HyperLink = Nothing
        Me.Label90.Left = 1.375!
        Me.Label90.Name = "Label90"
        Me.Label90.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label90.Text = ""
        Me.Label90.Top = 2.3125!
        Me.Label90.Width = 0.5625!
        '
        'Label91
        '
        Me.Label91.Border.BottomColor = System.Drawing.Color.Black
        Me.Label91.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label91.Border.LeftColor = System.Drawing.Color.Black
        Me.Label91.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label91.Border.RightColor = System.Drawing.Color.Black
        Me.Label91.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label91.Border.TopColor = System.Drawing.Color.Black
        Me.Label91.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label91.Height = 0.1875!
        Me.Label91.HyperLink = Nothing
        Me.Label91.Left = 2.0!
        Me.Label91.Name = "Label91"
        Me.Label91.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label91.Text = ""
        Me.Label91.Top = 2.3125!
        Me.Label91.Width = 0.75!
        '
        'Label92
        '
        Me.Label92.Border.BottomColor = System.Drawing.Color.Black
        Me.Label92.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label92.Border.LeftColor = System.Drawing.Color.Black
        Me.Label92.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label92.Border.RightColor = System.Drawing.Color.Black
        Me.Label92.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label92.Border.TopColor = System.Drawing.Color.Black
        Me.Label92.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label92.Height = 0.1875!
        Me.Label92.HyperLink = Nothing
        Me.Label92.Left = 2.75!
        Me.Label92.Name = "Label92"
        Me.Label92.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label92.Text = ""
        Me.Label92.Top = 2.3125!
        Me.Label92.Width = 2.875!
        '
        'Label93
        '
        Me.Label93.Border.BottomColor = System.Drawing.Color.Black
        Me.Label93.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label93.Border.LeftColor = System.Drawing.Color.Black
        Me.Label93.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label93.Border.RightColor = System.Drawing.Color.Black
        Me.Label93.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label93.Border.TopColor = System.Drawing.Color.Black
        Me.Label93.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label93.Height = 0.1875!
        Me.Label93.HyperLink = Nothing
        Me.Label93.Left = 5.5625!
        Me.Label93.Name = "Label93"
        Me.Label93.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label93.Text = ""
        Me.Label93.Top = 2.3125!
        Me.Label93.Visible = False
        Me.Label93.Width = 0.0625!
        '
        'Label94
        '
        Me.Label94.Border.BottomColor = System.Drawing.Color.Black
        Me.Label94.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label94.Border.LeftColor = System.Drawing.Color.Black
        Me.Label94.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label94.Border.RightColor = System.Drawing.Color.Black
        Me.Label94.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label94.Border.TopColor = System.Drawing.Color.Black
        Me.Label94.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label94.Height = 0.188!
        Me.Label94.HyperLink = Nothing
        Me.Label94.Left = 5.8125!
        Me.Label94.Name = "Label94"
        Me.Label94.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label94.Text = ""
        Me.Label94.Top = 2.3125!
        Me.Label94.Width = 0.875!
        '
        'Label95
        '
        Me.Label95.Border.BottomColor = System.Drawing.Color.Black
        Me.Label95.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label95.Border.LeftColor = System.Drawing.Color.Black
        Me.Label95.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label95.Border.RightColor = System.Drawing.Color.Black
        Me.Label95.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label95.Border.TopColor = System.Drawing.Color.Black
        Me.Label95.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label95.Height = 0.1875!
        Me.Label95.HyperLink = Nothing
        Me.Label95.Left = 6.75!
        Me.Label95.Name = "Label95"
        Me.Label95.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label95.Text = ""
        Me.Label95.Top = 2.3125!
        Me.Label95.Width = 0.875!
        '
        'Label96
        '
        Me.Label96.Border.BottomColor = System.Drawing.Color.Black
        Me.Label96.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label96.Border.LeftColor = System.Drawing.Color.Black
        Me.Label96.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label96.Border.RightColor = System.Drawing.Color.Black
        Me.Label96.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label96.Border.TopColor = System.Drawing.Color.Black
        Me.Label96.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label96.Height = 0.188!
        Me.Label96.HyperLink = Nothing
        Me.Label96.Left = 0.4895833!
        Me.Label96.Name = "Label96"
        Me.Label96.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label96.Text = ""
        Me.Label96.Top = 2.5!
        Me.Label96.Width = 0.5625!
        '
        'Label97
        '
        Me.Label97.Border.BottomColor = System.Drawing.Color.Black
        Me.Label97.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label97.Border.LeftColor = System.Drawing.Color.Black
        Me.Label97.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label97.Border.RightColor = System.Drawing.Color.Black
        Me.Label97.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label97.Border.TopColor = System.Drawing.Color.Black
        Me.Label97.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label97.Height = 0.188!
        Me.Label97.HyperLink = Nothing
        Me.Label97.Left = 1.375!
        Me.Label97.Name = "Label97"
        Me.Label97.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label97.Text = ""
        Me.Label97.Top = 2.5!
        Me.Label97.Width = 0.5625!
        '
        'Label98
        '
        Me.Label98.Border.BottomColor = System.Drawing.Color.Black
        Me.Label98.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label98.Border.LeftColor = System.Drawing.Color.Black
        Me.Label98.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label98.Border.RightColor = System.Drawing.Color.Black
        Me.Label98.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label98.Border.TopColor = System.Drawing.Color.Black
        Me.Label98.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label98.Height = 0.1875!
        Me.Label98.HyperLink = Nothing
        Me.Label98.Left = 2.0!
        Me.Label98.Name = "Label98"
        Me.Label98.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label98.Text = ""
        Me.Label98.Top = 2.5!
        Me.Label98.Width = 0.75!
        '
        'Label99
        '
        Me.Label99.Border.BottomColor = System.Drawing.Color.Black
        Me.Label99.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label99.Border.LeftColor = System.Drawing.Color.Black
        Me.Label99.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label99.Border.RightColor = System.Drawing.Color.Black
        Me.Label99.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label99.Border.TopColor = System.Drawing.Color.Black
        Me.Label99.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label99.Height = 0.1875!
        Me.Label99.HyperLink = Nothing
        Me.Label99.Left = 2.75!
        Me.Label99.Name = "Label99"
        Me.Label99.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label99.Text = ""
        Me.Label99.Top = 2.5!
        Me.Label99.Width = 2.875!
        '
        'Label100
        '
        Me.Label100.Border.BottomColor = System.Drawing.Color.Black
        Me.Label100.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label100.Border.LeftColor = System.Drawing.Color.Black
        Me.Label100.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label100.Border.RightColor = System.Drawing.Color.Black
        Me.Label100.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label100.Border.TopColor = System.Drawing.Color.Black
        Me.Label100.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label100.Height = 0.1875!
        Me.Label100.HyperLink = Nothing
        Me.Label100.Left = 5.5625!
        Me.Label100.Name = "Label100"
        Me.Label100.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label100.Text = ""
        Me.Label100.Top = 2.5!
        Me.Label100.Visible = False
        Me.Label100.Width = 0.0625!
        '
        'Label101
        '
        Me.Label101.Border.BottomColor = System.Drawing.Color.Black
        Me.Label101.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label101.Border.LeftColor = System.Drawing.Color.Black
        Me.Label101.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label101.Border.RightColor = System.Drawing.Color.Black
        Me.Label101.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label101.Border.TopColor = System.Drawing.Color.Black
        Me.Label101.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label101.Height = 0.188!
        Me.Label101.HyperLink = Nothing
        Me.Label101.Left = 5.8125!
        Me.Label101.Name = "Label101"
        Me.Label101.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label101.Text = ""
        Me.Label101.Top = 2.5!
        Me.Label101.Width = 0.875!
        '
        'Label102
        '
        Me.Label102.Border.BottomColor = System.Drawing.Color.Black
        Me.Label102.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label102.Border.LeftColor = System.Drawing.Color.Black
        Me.Label102.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label102.Border.RightColor = System.Drawing.Color.Black
        Me.Label102.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label102.Border.TopColor = System.Drawing.Color.Black
        Me.Label102.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label102.Height = 0.1875!
        Me.Label102.HyperLink = Nothing
        Me.Label102.Left = 6.75!
        Me.Label102.Name = "Label102"
        Me.Label102.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label102.Text = ""
        Me.Label102.Top = 2.5!
        Me.Label102.Width = 0.875!
        '
        'Label103
        '
        Me.Label103.Border.BottomColor = System.Drawing.Color.Black
        Me.Label103.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label103.Border.LeftColor = System.Drawing.Color.Black
        Me.Label103.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label103.Border.RightColor = System.Drawing.Color.Black
        Me.Label103.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label103.Border.TopColor = System.Drawing.Color.Black
        Me.Label103.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label103.Height = 0.25!
        Me.Label103.HyperLink = Nothing
        Me.Label103.Left = 6.75!
        Me.Label103.Name = "Label103"
        Me.Label103.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label103.Text = ""
        Me.Label103.Top = 3.25!
        Me.Label103.Width = 0.875!
        '
        'Label104
        '
        Me.Label104.Border.BottomColor = System.Drawing.Color.Black
        Me.Label104.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label104.Border.LeftColor = System.Drawing.Color.Black
        Me.Label104.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label104.Border.RightColor = System.Drawing.Color.Black
        Me.Label104.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label104.Border.TopColor = System.Drawing.Color.Black
        Me.Label104.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label104.Height = 0.25!
        Me.Label104.HyperLink = Nothing
        Me.Label104.Left = 6.75!
        Me.Label104.Name = "Label104"
        Me.Label104.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label104.Text = ""
        Me.Label104.Top = 3.5!
        Me.Label104.Width = 0.875!
        '
        'Label106
        '
        Me.Label106.Border.BottomColor = System.Drawing.Color.Black
        Me.Label106.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label106.Border.LeftColor = System.Drawing.Color.Black
        Me.Label106.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label106.Border.RightColor = System.Drawing.Color.Black
        Me.Label106.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label106.Border.TopColor = System.Drawing.Color.Black
        Me.Label106.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label106.Height = 0.25!
        Me.Label106.HyperLink = Nothing
        Me.Label106.Left = 6.75!
        Me.Label106.Name = "Label106"
        Me.Label106.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label106.Text = ""
        Me.Label106.Top = 3.75!
        Me.Label106.Width = 0.875!
        '
        'Label108
        '
        Me.Label108.Border.BottomColor = System.Drawing.Color.Black
        Me.Label108.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label108.Border.LeftColor = System.Drawing.Color.Black
        Me.Label108.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label108.Border.RightColor = System.Drawing.Color.Black
        Me.Label108.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label108.Border.TopColor = System.Drawing.Color.Black
        Me.Label108.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label108.Height = 0.25!
        Me.Label108.HyperLink = Nothing
        Me.Label108.Left = 6.75!
        Me.Label108.Name = "Label108"
        Me.Label108.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label108.Text = ""
        Me.Label108.Top = 4.0!
        Me.Label108.Visible = False
        Me.Label108.Width = 0.875!
        '
        'Label109
        '
        Me.Label109.Border.BottomColor = System.Drawing.Color.Black
        Me.Label109.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label109.Border.LeftColor = System.Drawing.Color.Black
        Me.Label109.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label109.Border.RightColor = System.Drawing.Color.Black
        Me.Label109.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label109.Border.TopColor = System.Drawing.Color.Black
        Me.Label109.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label109.Height = 0.1500001!
        Me.Label109.HyperLink = Nothing
        Me.Label109.Left = 2.875!
        Me.Label109.Name = "Label109"
        Me.Label109.Style = "text-align: left; font-weight: bold; font-size: 9pt; font-family: Arial; "
        Me.Label109.Text = "T/C"
        Me.Label109.Top = 3.4375!
        Me.Label109.Visible = False
        Me.Label109.Width = 1.125!
        '
        'Label110
        '
        Me.Label110.Border.BottomColor = System.Drawing.Color.Black
        Me.Label110.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label110.Border.LeftColor = System.Drawing.Color.Black
        Me.Label110.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label110.Border.RightColor = System.Drawing.Color.Black
        Me.Label110.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label110.Border.TopColor = System.Drawing.Color.Black
        Me.Label110.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label110.Height = 0.1875!
        Me.Label110.HyperLink = Nothing
        Me.Label110.Left = 6.5!
        Me.Label110.Name = "Label110"
        Me.Label110.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label110.Text = "C$"
        Me.Label110.Top = 3.25!
        Me.Label110.Width = 0.25!
        '
        'Label111
        '
        Me.Label111.Border.BottomColor = System.Drawing.Color.Black
        Me.Label111.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label111.Border.LeftColor = System.Drawing.Color.Black
        Me.Label111.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label111.Border.RightColor = System.Drawing.Color.Black
        Me.Label111.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label111.Border.TopColor = System.Drawing.Color.Black
        Me.Label111.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label111.Height = 0.1875!
        Me.Label111.HyperLink = Nothing
        Me.Label111.Left = 6.5!
        Me.Label111.Name = "Label111"
        Me.Label111.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label111.Text = "C$"
        Me.Label111.Top = 3.5!
        Me.Label111.Width = 0.25!
        '
        'Label113
        '
        Me.Label113.Border.BottomColor = System.Drawing.Color.Black
        Me.Label113.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label113.Border.LeftColor = System.Drawing.Color.Black
        Me.Label113.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label113.Border.RightColor = System.Drawing.Color.Black
        Me.Label113.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label113.Border.TopColor = System.Drawing.Color.Black
        Me.Label113.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label113.Height = 0.1875!
        Me.Label113.HyperLink = Nothing
        Me.Label113.Left = 6.5!
        Me.Label113.Name = "Label113"
        Me.Label113.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label113.Text = "C$"
        Me.Label113.Top = 3.75!
        Me.Label113.Width = 0.25!
        '
        'Label114
        '
        Me.Label114.Border.BottomColor = System.Drawing.Color.Black
        Me.Label114.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label114.Border.LeftColor = System.Drawing.Color.Black
        Me.Label114.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label114.Border.RightColor = System.Drawing.Color.Black
        Me.Label114.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label114.Border.TopColor = System.Drawing.Color.Black
        Me.Label114.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label114.Height = 0.188!
        Me.Label114.HyperLink = Nothing
        Me.Label114.Left = 0.4895833!
        Me.Label114.Name = "Label114"
        Me.Label114.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label114.Text = ""
        Me.Label114.Top = 2.6875!
        Me.Label114.Width = 0.5625!
        '
        'Label115
        '
        Me.Label115.Border.BottomColor = System.Drawing.Color.Black
        Me.Label115.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label115.Border.LeftColor = System.Drawing.Color.Black
        Me.Label115.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label115.Border.RightColor = System.Drawing.Color.Black
        Me.Label115.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label115.Border.TopColor = System.Drawing.Color.Black
        Me.Label115.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label115.Height = 0.188!
        Me.Label115.HyperLink = Nothing
        Me.Label115.Left = 1.375!
        Me.Label115.Name = "Label115"
        Me.Label115.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label115.Text = ""
        Me.Label115.Top = 2.6875!
        Me.Label115.Width = 0.5625!
        '
        'Label116
        '
        Me.Label116.Border.BottomColor = System.Drawing.Color.Black
        Me.Label116.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label116.Border.LeftColor = System.Drawing.Color.Black
        Me.Label116.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label116.Border.RightColor = System.Drawing.Color.Black
        Me.Label116.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label116.Border.TopColor = System.Drawing.Color.Black
        Me.Label116.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label116.Height = 0.1875!
        Me.Label116.HyperLink = Nothing
        Me.Label116.Left = 2.0!
        Me.Label116.Name = "Label116"
        Me.Label116.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label116.Text = ""
        Me.Label116.Top = 2.6875!
        Me.Label116.Width = 0.75!
        '
        'Label117
        '
        Me.Label117.Border.BottomColor = System.Drawing.Color.Black
        Me.Label117.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label117.Border.LeftColor = System.Drawing.Color.Black
        Me.Label117.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label117.Border.RightColor = System.Drawing.Color.Black
        Me.Label117.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label117.Border.TopColor = System.Drawing.Color.Black
        Me.Label117.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label117.Height = 0.1875!
        Me.Label117.HyperLink = Nothing
        Me.Label117.Left = 2.75!
        Me.Label117.Name = "Label117"
        Me.Label117.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label117.Text = ""
        Me.Label117.Top = 2.6875!
        Me.Label117.Width = 2.875!
        '
        'Label118
        '
        Me.Label118.Border.BottomColor = System.Drawing.Color.Black
        Me.Label118.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label118.Border.LeftColor = System.Drawing.Color.Black
        Me.Label118.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label118.Border.RightColor = System.Drawing.Color.Black
        Me.Label118.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label118.Border.TopColor = System.Drawing.Color.Black
        Me.Label118.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label118.Height = 0.1875!
        Me.Label118.HyperLink = Nothing
        Me.Label118.Left = 5.5625!
        Me.Label118.Name = "Label118"
        Me.Label118.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label118.Text = ""
        Me.Label118.Top = 2.6875!
        Me.Label118.Visible = False
        Me.Label118.Width = 0.0625!
        '
        'Label119
        '
        Me.Label119.Border.BottomColor = System.Drawing.Color.Black
        Me.Label119.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label119.Border.LeftColor = System.Drawing.Color.Black
        Me.Label119.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label119.Border.RightColor = System.Drawing.Color.Black
        Me.Label119.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label119.Border.TopColor = System.Drawing.Color.Black
        Me.Label119.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label119.Height = 0.188!
        Me.Label119.HyperLink = Nothing
        Me.Label119.Left = 5.8125!
        Me.Label119.Name = "Label119"
        Me.Label119.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label119.Text = ""
        Me.Label119.Top = 2.6875!
        Me.Label119.Width = 0.875!
        '
        'Label120
        '
        Me.Label120.Border.BottomColor = System.Drawing.Color.Black
        Me.Label120.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label120.Border.LeftColor = System.Drawing.Color.Black
        Me.Label120.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label120.Border.RightColor = System.Drawing.Color.Black
        Me.Label120.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label120.Border.TopColor = System.Drawing.Color.Black
        Me.Label120.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label120.Height = 0.1875!
        Me.Label120.HyperLink = Nothing
        Me.Label120.Left = 6.75!
        Me.Label120.Name = "Label120"
        Me.Label120.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label120.Text = ""
        Me.Label120.Top = 2.6875!
        Me.Label120.Width = 0.875!
        '
        'Label121
        '
        Me.Label121.Border.BottomColor = System.Drawing.Color.Black
        Me.Label121.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label121.Border.LeftColor = System.Drawing.Color.Black
        Me.Label121.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label121.Border.RightColor = System.Drawing.Color.Black
        Me.Label121.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label121.Border.TopColor = System.Drawing.Color.Black
        Me.Label121.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label121.Height = 0.188!
        Me.Label121.HyperLink = Nothing
        Me.Label121.Left = 0.4895833!
        Me.Label121.Name = "Label121"
        Me.Label121.Style = "text-align: center; font-size: 11.25pt; font-family: Arial; "
        Me.Label121.Text = ""
        Me.Label121.Top = 2.875!
        Me.Label121.Width = 0.5625!
        '
        'Label122
        '
        Me.Label122.Border.BottomColor = System.Drawing.Color.Black
        Me.Label122.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label122.Border.LeftColor = System.Drawing.Color.Black
        Me.Label122.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label122.Border.RightColor = System.Drawing.Color.Black
        Me.Label122.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label122.Border.TopColor = System.Drawing.Color.Black
        Me.Label122.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label122.Height = 0.188!
        Me.Label122.HyperLink = Nothing
        Me.Label122.Left = 1.375!
        Me.Label122.Name = "Label122"
        Me.Label122.Style = "text-align: center; font-size: 9pt; font-family: Arial; "
        Me.Label122.Text = ""
        Me.Label122.Top = 2.875!
        Me.Label122.Width = 0.5625!
        '
        'Label123
        '
        Me.Label123.Border.BottomColor = System.Drawing.Color.Black
        Me.Label123.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label123.Border.LeftColor = System.Drawing.Color.Black
        Me.Label123.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label123.Border.RightColor = System.Drawing.Color.Black
        Me.Label123.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label123.Border.TopColor = System.Drawing.Color.Black
        Me.Label123.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label123.Height = 0.1875!
        Me.Label123.HyperLink = Nothing
        Me.Label123.Left = 2.0!
        Me.Label123.Name = "Label123"
        Me.Label123.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label123.Text = ""
        Me.Label123.Top = 2.875!
        Me.Label123.Width = 0.75!
        '
        'Label124
        '
        Me.Label124.Border.BottomColor = System.Drawing.Color.Black
        Me.Label124.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label124.Border.LeftColor = System.Drawing.Color.Black
        Me.Label124.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label124.Border.RightColor = System.Drawing.Color.Black
        Me.Label124.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label124.Border.TopColor = System.Drawing.Color.Black
        Me.Label124.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label124.Height = 0.1875!
        Me.Label124.HyperLink = Nothing
        Me.Label124.Left = 2.75!
        Me.Label124.Name = "Label124"
        Me.Label124.Style = "font-size: 9pt; font-family: Arial; "
        Me.Label124.Text = ""
        Me.Label124.Top = 2.875!
        Me.Label124.Width = 2.875!
        '
        'Label127
        '
        Me.Label127.Border.BottomColor = System.Drawing.Color.Black
        Me.Label127.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label127.Border.LeftColor = System.Drawing.Color.Black
        Me.Label127.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label127.Border.RightColor = System.Drawing.Color.Black
        Me.Label127.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label127.Border.TopColor = System.Drawing.Color.Black
        Me.Label127.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label127.Height = 0.1875!
        Me.Label127.HyperLink = Nothing
        Me.Label127.Left = 5.5625!
        Me.Label127.Name = "Label127"
        Me.Label127.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label127.Text = ""
        Me.Label127.Top = 2.875!
        Me.Label127.Visible = False
        Me.Label127.Width = 0.0625!
        '
        'Label128
        '
        Me.Label128.Border.BottomColor = System.Drawing.Color.Black
        Me.Label128.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label128.Border.LeftColor = System.Drawing.Color.Black
        Me.Label128.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label128.Border.RightColor = System.Drawing.Color.Black
        Me.Label128.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label128.Border.TopColor = System.Drawing.Color.Black
        Me.Label128.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label128.Height = 0.188!
        Me.Label128.HyperLink = Nothing
        Me.Label128.Left = 5.8125!
        Me.Label128.Name = "Label128"
        Me.Label128.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label128.Text = ""
        Me.Label128.Top = 2.875!
        Me.Label128.Width = 0.875!
        '
        'Label129
        '
        Me.Label129.Border.BottomColor = System.Drawing.Color.Black
        Me.Label129.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label129.Border.LeftColor = System.Drawing.Color.Black
        Me.Label129.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label129.Border.RightColor = System.Drawing.Color.Black
        Me.Label129.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label129.Border.TopColor = System.Drawing.Color.Black
        Me.Label129.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label129.Height = 0.1875!
        Me.Label129.HyperLink = Nothing
        Me.Label129.Left = 6.75!
        Me.Label129.Name = "Label129"
        Me.Label129.Style = "text-align: right; font-size: 11.25pt; font-family: Arial; "
        Me.Label129.Text = ""
        Me.Label129.Top = 2.875!
        Me.Label129.Width = 0.875!
        '
        'Label107
        '
        Me.Label107.Border.BottomColor = System.Drawing.Color.Black
        Me.Label107.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label107.Border.LeftColor = System.Drawing.Color.Black
        Me.Label107.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label107.Border.RightColor = System.Drawing.Color.Black
        Me.Label107.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label107.Border.TopColor = System.Drawing.Color.Black
        Me.Label107.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label107.Height = 0.1875!
        Me.Label107.HyperLink = Nothing
        Me.Label107.Left = 6.5625!
        Me.Label107.Name = "Label107"
        Me.Label107.Style = "text-align: right; font-size: 9pt; font-family: Arial; "
        Me.Label107.Text = "Label107"
        Me.Label107.Top = 0.4375!
        Me.Label107.Width = 1.0!
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DataDynamics.ActiveReports.ARControl() {Me.Label, Me.Label1, Me.Label2, Me.Label3, Me.Label4, Me.Label107, Me.lblDireccion})
        Me.PageHeader.Height = 2.270833!
        Me.PageHeader.Name = "PageHeader"
        '
        'Label
        '
        Me.Label.Border.BottomColor = System.Drawing.Color.Black
        Me.Label.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label.Border.LeftColor = System.Drawing.Color.Black
        Me.Label.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label.Border.RightColor = System.Drawing.Color.Black
        Me.Label.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label.Border.TopColor = System.Drawing.Color.Black
        Me.Label.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label.Height = 0.15!
        Me.Label.HyperLink = Nothing
        Me.Label.Left = 1.375!
        Me.Label.Name = "Label"
        Me.Label.Style = "font-size: 9pt; "
        Me.Label.Text = "Label"
        Me.Label.Top = 1.25!
        Me.Label.Width = 4.0!
        '
        'Label1
        '
        Me.Label1.Border.BottomColor = System.Drawing.Color.Black
        Me.Label1.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label1.Border.LeftColor = System.Drawing.Color.Black
        Me.Label1.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label1.Border.RightColor = System.Drawing.Color.Black
        Me.Label1.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label1.Border.TopColor = System.Drawing.Color.Black
        Me.Label1.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label1.Height = 0.1375!
        Me.Label1.HyperLink = Nothing
        Me.Label1.Left = 1.5625!
        Me.Label1.Name = "Label1"
        Me.Label1.Style = "font-size: 9pt; "
        Me.Label1.Text = "Label1"
        Me.Label1.Top = 1.875!
        Me.Label1.Width = 3.0!
        '
        'Label2
        '
        Me.Label2.Border.BottomColor = System.Drawing.Color.Black
        Me.Label2.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label2.Border.LeftColor = System.Drawing.Color.Black
        Me.Label2.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label2.Border.RightColor = System.Drawing.Color.Black
        Me.Label2.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label2.Border.TopColor = System.Drawing.Color.Black
        Me.Label2.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label2.Height = 0.15!
        Me.Label2.HyperLink = Nothing
        Me.Label2.Left = 5.75!
        Me.Label2.Name = "Label2"
        Me.Label2.Style = "text-align: center; font-size: 9pt; "
        Me.Label2.Text = "Label2"
        Me.Label2.Top = 0.9375!
        Me.Label2.Width = 0.5!
        '
        'Label3
        '
        Me.Label3.Border.BottomColor = System.Drawing.Color.Black
        Me.Label3.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label3.Border.LeftColor = System.Drawing.Color.Black
        Me.Label3.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label3.Border.RightColor = System.Drawing.Color.Black
        Me.Label3.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label3.Border.TopColor = System.Drawing.Color.Black
        Me.Label3.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label3.Height = 0.15!
        Me.Label3.HyperLink = Nothing
        Me.Label3.Left = 6.3125!
        Me.Label3.Name = "Label3"
        Me.Label3.Style = "text-align: center; font-size: 9pt; "
        Me.Label3.Text = "Label3"
        Me.Label3.Top = 0.9375!
        Me.Label3.Width = 0.5!
        '
        'Label4
        '
        Me.Label4.Border.BottomColor = System.Drawing.Color.Black
        Me.Label4.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label4.Border.LeftColor = System.Drawing.Color.Black
        Me.Label4.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label4.Border.RightColor = System.Drawing.Color.Black
        Me.Label4.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label4.Border.TopColor = System.Drawing.Color.Black
        Me.Label4.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.Label4.Height = 0.15!
        Me.Label4.HyperLink = Nothing
        Me.Label4.Left = 7.0625!
        Me.Label4.Name = "Label4"
        Me.Label4.Style = "text-align: center; font-size: 9pt; "
        Me.Label4.Text = "Label4"
        Me.Label4.Top = 0.9375!
        Me.Label4.Width = 0.5!
        '
        'lblDireccion
        '
        Me.lblDireccion.Border.BottomColor = System.Drawing.Color.Black
        Me.lblDireccion.Border.BottomStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.lblDireccion.Border.LeftColor = System.Drawing.Color.Black
        Me.lblDireccion.Border.LeftStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.lblDireccion.Border.RightColor = System.Drawing.Color.Black
        Me.lblDireccion.Border.RightStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.lblDireccion.Border.TopColor = System.Drawing.Color.Black
        Me.lblDireccion.Border.TopStyle = DataDynamics.ActiveReports.BorderLineStyle.None
        Me.lblDireccion.Height = 0.15!
        Me.lblDireccion.HyperLink = Nothing
        Me.lblDireccion.Left = 1.5625!
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Style = "font-size: 9pt; "
        Me.lblDireccion.Text = "Label"
        Me.lblDireccion.Top = 1.5!
        Me.lblDireccion.Width = 4.0!
        '
        'PageFooter
        '
        Me.PageFooter.Height = 0.04166667!
        Me.PageFooter.Name = "PageFooter"
        '
        'actrptFactContado
        '
        Me.MasterReport = False
        Me.PageSettings.DefaultPaperSize = False
        Me.PageSettings.Margins.Bottom = 0.2!
        Me.PageSettings.Margins.Left = 0.1!
        Me.PageSettings.Margins.Right = 0.5!
        Me.PageSettings.Margins.Top = 0.5!
        Me.PageSettings.Orientation = DataDynamics.ActiveReports.Document.PageOrientation.Portrait
        Me.PageSettings.PaperHeight = 11.0!
        Me.PageSettings.PaperWidth = 8.5!
        Me.PrintWidth = 7.78125!
        Me.Sections.Add(Me.PageHeader)
        Me.Sections.Add(Me.Detail)
        Me.Sections.Add(Me.PageFooter)
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule(resources.GetString("$this.StyleSheet"), "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" & _
                    "ld; font-size: 16pt; font-size-adjust: inherit; font-stretch: inherit; ", "Heading1", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: Times New Roman; font-style: italic; font-variant: inherit; font-wei" & _
                    "ght: bold; font-size: 14pt; font-size-adjust: inherit; font-stretch: inherit; ", "Heading2", "Normal"))
        Me.StyleSheet.Add(New DDCssLib.StyleSheetRule("font-family: inherit; font-style: inherit; font-variant: inherit; font-weight: bo" & _
                    "ld; font-size: 13pt; font-size-adjust: inherit; font-stretch: inherit; ", "Heading3", "Normal"))
        CType(Me.Label5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label20, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label21, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label22, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label23, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label24, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label27, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label28, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label29, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label30, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label31, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label32, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label33, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label34, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label35, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label36, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label37, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label38, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label39, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label40, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label41, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label42, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label43, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label44, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label45, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label46, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label47, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label48, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label49, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label50, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label51, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label52, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label53, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label54, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label55, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label56, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label57, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label58, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label59, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label60, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label61, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label62, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label63, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label64, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label65, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label66, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label67, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label68, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label69, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label70, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label71, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label72, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label73, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label74, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label75, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label76, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label77, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label78, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label79, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label80, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label81, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label82, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label83, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label84, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label85, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label86, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label87, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label88, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label89, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label90, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label91, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label92, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label93, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label94, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label95, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label96, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label97, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label98, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label99, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label100, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label101, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label102, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label103, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label104, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label106, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label108, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label109, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label110, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label111, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label113, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label114, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label115, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label116, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label117, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label118, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label119, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label120, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label121, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label122, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label123, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label124, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label127, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label128, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label129, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label107, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Label4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblDireccion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

#End Region

    Public lblCollection As New Collection

    Private Sub RspactrptFactContado_ReportStart(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportStart

        Dim intLblIncr As Integer

        lblCollection.Add(Label5)
        lblCollection.Add(Label6)
        lblCollection.Add(Label7)
        lblCollection.Add(Label8)
        lblCollection.Add(Label9)
        lblCollection.Add(Label10)
        lblCollection.Add(Label11)
        lblCollection.Add(Label12)
        lblCollection.Add(Label13)
        lblCollection.Add(Label14)
        lblCollection.Add(Label15)
        lblCollection.Add(Label16)
        lblCollection.Add(Label17)
        lblCollection.Add(Label18)
        lblCollection.Add(Label19)
        lblCollection.Add(Label20)
        lblCollection.Add(Label21)
        lblCollection.Add(Label22)
        lblCollection.Add(Label23)
        lblCollection.Add(Label24)
        lblCollection.Add(Label25)
        lblCollection.Add(Label26)
        lblCollection.Add(Label27)
        lblCollection.Add(Label28)
        lblCollection.Add(Label29)
        lblCollection.Add(Label30)
        lblCollection.Add(Label31)
        lblCollection.Add(Label32)
        lblCollection.Add(Label33)
        lblCollection.Add(Label34)
        lblCollection.Add(Label35)
        lblCollection.Add(Label36)
        lblCollection.Add(Label37)
        lblCollection.Add(Label38)
        lblCollection.Add(Label39)
        lblCollection.Add(Label40)
        lblCollection.Add(Label41)
        lblCollection.Add(Label42)
        lblCollection.Add(Label43)
        lblCollection.Add(Label44)
        lblCollection.Add(Label45)
        lblCollection.Add(Label46)
        lblCollection.Add(Label47)
        lblCollection.Add(Label48)
        lblCollection.Add(Label49)
        lblCollection.Add(Label50)
        lblCollection.Add(Label51)
        lblCollection.Add(Label52)
        lblCollection.Add(Label53)
        lblCollection.Add(Label54)
        lblCollection.Add(Label55)
        lblCollection.Add(Label56)
        lblCollection.Add(Label57)
        lblCollection.Add(Label58)
        lblCollection.Add(Label59)
        lblCollection.Add(Label60)
        lblCollection.Add(Label61)
        lblCollection.Add(Label62)
        lblCollection.Add(Label63)
        lblCollection.Add(Label64)
        lblCollection.Add(Label65)
        lblCollection.Add(Label66)
        lblCollection.Add(Label67)
        lblCollection.Add(Label68)
        lblCollection.Add(Label69)
        lblCollection.Add(Label70)
        lblCollection.Add(Label71)
        lblCollection.Add(Label72)
        lblCollection.Add(Label73)
        lblCollection.Add(Label74)
        lblCollection.Add(Label75)
        lblCollection.Add(Label76)
        lblCollection.Add(Label77)
        lblCollection.Add(Label78)
        lblCollection.Add(Label79)
        lblCollection.Add(Label80)
        lblCollection.Add(Label81)
        lblCollection.Add(Label82)
        lblCollection.Add(Label83)
        lblCollection.Add(Label84)
        lblCollection.Add(Label85)
        lblCollection.Add(Label86)
        lblCollection.Add(Label87)
        lblCollection.Add(Label88)
        lblCollection.Add(Label89)
        lblCollection.Add(Label90)
        lblCollection.Add(Label91)
        lblCollection.Add(Label92)
        lblCollection.Add(Label93)
        lblCollection.Add(Label94)
        lblCollection.Add(Label95)
        lblCollection.Add(Label96)
        lblCollection.Add(Label97)
        lblCollection.Add(Label98)
        lblCollection.Add(Label99)
        lblCollection.Add(Label100)
        lblCollection.Add(Label101)
        lblCollection.Add(Label102)
        lblCollection.Add(Label114)
        lblCollection.Add(Label115)
        lblCollection.Add(Label116)
        lblCollection.Add(Label117)
        lblCollection.Add(Label118)
        lblCollection.Add(Label119)
        lblCollection.Add(Label120)
        lblCollection.Add(Label121)
        lblCollection.Add(Label122)
        lblCollection.Add(Label123)
        lblCollection.Add(Label124)
        lblCollection.Add(Label127)
        lblCollection.Add(Label128)
        lblCollection.Add(Label129)

        Label2.Text = intDiaFact
        Label3.Text = strMesFact
        Label4.Text = lngYearFact
        Label.Text = UCase(strClienteFact)
        lblDireccion.Text = UCase(strDireccionClienteFact)
        Label1.Text = UCase(strVendedor)
        'Label103.Text = "U$ " & CStr(Format(dblSubtotal, "#,##0.#0"))  // TipoCambio
        'Label104.Text = "U$ " & CStr(Format(dblImpuesto, "#,##0.#0"))  // TipoCambio
        'Label105.Text = "U$ " & CStr(Format(dblRetencion, "#,##0.#0")) // TipoCambio
        'Label106.Text = "U$ " & CStr(Format(dblTotal, "#,##0.#0"))     // TipoCambio
        Label103.Text = Format(dblSubtotal, "#,##0.#0")
        Label104.Text = Format(dblImpuesto, "#,##0.#0")
        'Label105.Text = Format(dblRetencion, "#,##0.#0")
        Label106.Text = Format(dblTotal, "#,##0.#0")
        Label107.Text = strNumeroFact
        Label108.Text = strValorFactCOR
        Label109.Text = "T/C  " & CStr(dblTipoCambio)
        intLblIncr = 0
        For intIncr = 0 To 25
            If arrContado(intIncr, 0) = "" Then
                Exit For
            End If
            For intIncr2 = 0 To 6
                intLblIncr = intLblIncr + 1
                lblCollection(intLblIncr).text = arrContado(intIncr, intIncr2)
                If intIncr2 = 5 Then
                    If lblCollection(intLblIncr).text = "Si" Then
                        lblCollection(intLblIncr).text = "*"
                    End If
                End If
            Next intIncr2
        Next intIncr

        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PageSettings.PaperHeight = 11.0F
        Me.PageSettings.PaperWidth = 8.5F
        Me.Document.Printer.PrinterName = ""
    End Sub

    Private Sub RspactrptFactContado_ReportEnd(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.ReportEnd
        Me.Document.Print(True, False)

    End Sub

    Private Sub Detail_Format(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Detail.Format

    End Sub
End Class
