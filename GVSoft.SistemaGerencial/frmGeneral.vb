Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Text

Public Class frmGeneral
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents MSFlexGrid As AxMSFlexGridLib.AxMSFlexGrid
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmGeneral))
        Me.MSFlexGrid = New AxMSFlexGridLib.AxMSFlexGrid
        Me.Splitter1 = New System.Windows.Forms.Splitter
        CType(Me.MSFlexGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MSFlexGrid
        '
        Me.MSFlexGrid.Location = New System.Drawing.Point(8, 8)
        Me.MSFlexGrid.Name = "MSFlexGrid"
        Me.MSFlexGrid.OcxState = CType(resources.GetObject("MSFlexGrid.OcxState"), System.Windows.Forms.AxHost.State)
        Me.MSFlexGrid.Size = New System.Drawing.Size(680, 152)
        Me.MSFlexGrid.TabIndex = 1
        '
        'Splitter1
        '
        Me.Splitter1.Location = New System.Drawing.Point(0, 0)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(3, 163)
        Me.Splitter1.TabIndex = 2
        Me.Splitter1.TabStop = False
        '
        'frmGeneral
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(690, 163)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.MSFlexGrid)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmGeneral"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmGeneral"
        CType(Me.MSFlexGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmGeneral_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim cmdTmp As New SqlCommand("sp_General", cnnAgro2K)
        Dim prmTmp01 As New SqlParameter

        With prmTmp01
            .ParameterName = "@intModulo"
            .SqlDbType = SqlDbType.Int
            .Value = intModulo
        End With
        With cmdTmp
            .Parameters.Add(prmTmp01)
            .CommandType = CommandType.StoredProcedure
        End With

        If cmdTmp.Connection.State = ConnectionState.Open Then
            cmdTmp.Connection.Close()
        End If
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        cnnAgro2K.Open()
        cmdTmp.Connection = cnnAgro2K

        Try
            dtrAgro2K = cmdTmp.ExecuteReader
            CrearGrids()
            CargarDetalle()
        Catch exc As Exception
            MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Generación de la Información")
        Finally
            dtrAgro2K.Close()
            cmdTmp.Connection.Close()
            cnnAgro2K.Close()
        End Try
        strUbicar = ""

    End Sub

    Private Sub frmGeneral_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing

        blnUbicar = True

    End Sub

    Private Sub frmGeneral_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

    End Sub

    Sub CrearGrids()

        MSFlexGrid.Row = 0
        Select Case intModulo
            Case 0 : MSFlexGrid.Cols = 4 : MSFlexGrid.FormatString = "<Código              |<Nombre                                  |<Apellido                      |<Cargo                               "
            Case 1, 2, 11, 13, 22, 25, 26 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Código              |<Descripción                                                                 |<Estado        "
            Case 3 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Código              |<Descripción                                      |<Departamento                   "
            Case 4, 6, 7, 8, 9 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Código              |<Descripción                                      |<Estado        "
            Case 5 : MSFlexGrid.Cols = 4 : MSFlexGrid.FormatString = "<Código              |<Nombre                                                          |<Cta Contable         |<Estado      "
            Case 10 : MSFlexGrid.Cols = 4 : MSFlexGrid.FormatString = "<Código              |<Nombre                                   |<Tipo             |<Estado        "
            Case 12 : MSFlexGrid.Cols = 5 : MSFlexGrid.FormatString = "<Cantidad     |<Unidad       |<Cantidad     |<Unidad       |<Estado        "
            Case 15 : MSFlexGrid.Cols = 6 : MSFlexGrid.FormatString = "<Fecha               |<Documento       |<Agencia                      |<Producto                          |<Agencia                      |<Producto                          "
            Case 19 : MSFlexGrid.Cols = 2 : MSFlexGrid.FormatString = "<Fecha               |<    Cambio"
            Case 23 : MSFlexGrid.Cols = 2 : MSFlexGrid.FormatString = "<Cuenta               |<Descripción                                                               "
            Case 24 : MSFlexGrid.Cols = 5 : MSFlexGrid.FormatString = "<TipoFactura         |<Agencia                                  |<Numero              |<Estado         |"
            Case 27 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Código              |<Nombre                                                                   |<Estado         "
            Case 28 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Cuenta                        |<Descripción                                                                   |<Estado         "
            Case 29 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<CkInicial   |<CkFinal      |<Cuenta Bancaria                                  "
            Case 35 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Vendedor        |<Nombre                                     |<Estrato                       "
            Case 42 : MSFlexGrid.Cols = 3 : MSFlexGrid.FormatString = "<Beneficiario    |<Nombre                                     |<Estado                        "
        End Select

    End Sub

    Sub CargarDetalle()

        intIncr = 1
        While dtrAgro2K.Read
            intIncr = intIncr + 1
            MSFlexGrid.Rows = intIncr
            MSFlexGrid.Row = intIncr - 1
            MSFlexGrid.Col = 0
            MSFlexGrid.Text = dtrAgro2K.GetValue(0)
            MSFlexGrid.Col = 1
            MSFlexGrid.Text = dtrAgro2K.GetValue(1)
            If intModulo <> 19 And intModulo <> 23 Then
                MSFlexGrid.Col = 2
                MSFlexGrid.Text = dtrAgro2K.GetValue(2)
            End If
            If intModulo = 15 Then
                MSFlexGrid.Col = 3
                MSFlexGrid.Text = dtrAgro2K.GetValue(3)
                MSFlexGrid.Col = 4
                MSFlexGrid.Text = dtrAgro2K.GetValue(4)
                MSFlexGrid.Col = 5
                MSFlexGrid.Text = dtrAgro2K.GetValue(5)
            ElseIf intModulo = 0 Or intModulo = 5 Or intModulo = 10 Then
                MSFlexGrid.Col = 3
                MSFlexGrid.Text = dtrAgro2K.GetValue(3)
            ElseIf intModulo = 12 Or intModulo = 24 Then
                MSFlexGrid.Col = 3
                MSFlexGrid.Text = dtrAgro2K.GetValue(3)
                MSFlexGrid.Col = 4
                MSFlexGrid.Text = dtrAgro2K.GetValue(4)
            End If
        End While

    End Sub

    Private Sub MSFlexGrid_DblClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles MSFlexGrid.DblClick

        MSFlexGrid.Col = 0
        strUbicar = MSFlexGrid.Text
        If intModulo = 11 Then
            MSFlexGrid.Col = 1
            strUbicar02 = MSFlexGrid.Text
        ElseIf intModulo = 12 Then
            MSFlexGrid.Col = 1
            strUbicar = MSFlexGrid.Text
            MSFlexGrid.Col = 3
            strUbicar02 = MSFlexGrid.Text
        ElseIf intModulo = 17 Then
            MSFlexGrid.Col = 4
            strUbicar = MSFlexGrid.Text
        ElseIf intModulo = 35 Then
            MSFlexGrid.Col = 2
            strUbicar02 = MSFlexGrid.Text
        End If
        Me.Close()

    End Sub

End Class
