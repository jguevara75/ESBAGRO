Imports System.Data.SqlClient
Imports Microsoft.Office.Interop

Public Class frmRptComisiones
    Inherits DevComponents.DotNetBar.Office2007Form
    'Inherits System.Windows.Forms.Form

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
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents MSFlexGrid2 As AxMSFlexGridLib.AxMSFlexGrid
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem2 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmRptComisiones))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.MSFlexGrid2 = New AxMSFlexGridLib.AxMSFlexGrid
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.ComboBox2 = New System.Windows.Forms.ComboBox
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
        Me.ComboBox1 = New System.Windows.Forms.ComboBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.MainMenu1 = New System.Windows.Forms.MainMenu
        Me.MenuItem1 = New System.Windows.Forms.MenuItem
        Me.MenuItem2 = New System.Windows.Forms.MenuItem
        Me.MenuItem3 = New System.Windows.Forms.MenuItem
        Me.GroupBox2.SuspendLayout()
        CType(Me.MSFlexGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.MSFlexGrid2)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(8, 88)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(752, 328)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Datos de los Recibos para el Pago de Comisiones"
        '
        'MSFlexGrid2
        '
        Me.MSFlexGrid2.ContainingControl = Me
        Me.MSFlexGrid2.Location = New System.Drawing.Point(8, 24)
        Me.MSFlexGrid2.Name = "MSFlexGrid2"
        Me.MSFlexGrid2.OcxState = CType(resources.GetObject("MSFlexGrid2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.MSFlexGrid2.Size = New System.Drawing.Size(736, 296)
        Me.MSFlexGrid2.TabIndex = 53
        Me.MSFlexGrid2.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ComboBox2)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker2)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.ComboBox1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(8, 24)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(752, 56)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos del Producto"
        '
        'ComboBox2
        '
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.Location = New System.Drawing.Point(288, 24)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(16, 21)
        Me.ComboBox2.TabIndex = 9
        Me.ComboBox2.Visible = False
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.DateTimePicker2.Location = New System.Drawing.Point(560, 24)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(96, 20)
        Me.DateTimePicker2.TabIndex = 8
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.DateTimePicker1.Location = New System.Drawing.Point(384, 24)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(96, 20)
        Me.DateTimePicker1.TabIndex = 7
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.Location = New System.Drawing.Point(72, 24)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(232, 21)
        Me.ComboBox1.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(488, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Fecha Final"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(312, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Fecha Inicial"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Vendedor"
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem2, Me.MenuItem3})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.Text = "Generar"
        '
        'MenuItem2
        '
        Me.MenuItem2.Index = 1
        Me.MenuItem2.Text = "Exportar"
        '
        'MenuItem3
        '
        Me.MenuItem3.Index = 2
        Me.MenuItem3.Text = "Salir"
        '
        'frmRptComisiones
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(768, 423)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Menu = Me.MainMenu1
        Me.MinimizeBox = False
        Me.Name = "frmRptComisiones"
        Me.Text = "frmRptComisiones"
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.MSFlexGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmRptComisiones_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        Cargar()
        MSFlexGrid2.FormatString = "num_rec |<fec_rec |<num_fac |<fec_fac |>días |<cod_cli |<nom_cli |<cod_vend |<des_rec |>suc |>pendiente |>monto |>impuesto |>Veter Flores Hortalizas |>Semillas de Pasto |>Agroq Cuajo Pfizer |>VET % |>SEM % |>AGR % |>Total  "

    End Sub

    Private Sub frmRptComisiones_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

    End Sub

    Sub Cargar()

        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If
        If cmdAgro2K.Connection.State = ConnectionState.Open Then
            cmdAgro2K.Connection.Close()
        End If
        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        strQuery = ""
        strQuery = "Select Registro, Nombre From prm_Vendedores where estado <> 2"
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            ComboBox1.Items.Add(dtrAgro2K.GetValue(1))
            ComboBox2.Items.Add(dtrAgro2K.GetValue(0))
        End While
        dtrAgro2K.Close()
        cmdAgro2K.Connection.Close()
        cnnAgro2K.Close()

    End Sub

    Private Sub MenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem1.Click

        MSFlexGrid2.Clear()
        MSFlexGrid2.Rows = 1
        MSFlexGrid2.FormatString = "num_rec |<fec_rec |<num_fac |<fec_fac |>días |<cod_cli |<nom_cli |<cod_vend |<des_rec |>suc |>pendiente |>monto |>impuesto |>Veter Flores Hortalizas |>Semillas de Pasto |>Agroq Cuajo Pfizer |>VET % |>SEM % |>AGR % |>Total  "
        Me.Cursor = Cursors.WaitCursor
        Dim cmdTmp As New SqlCommand("sp_RptComisiones", cnnAgro2K)
        Dim prmTmp01 As New SqlParameter
        Dim prmTmp02 As New SqlParameter
        Dim prmTmp03 As New SqlParameter

        ComboBox2.SelectedIndex = ComboBox1.SelectedIndex
        With prmTmp01
            .ParameterName = "@VendRegistro"
            .SqlDbType = SqlDbType.TinyInt
            .Value = ComboBox2.SelectedItem
        End With
        With prmTmp02
            .ParameterName = "@NumFechaIni"
            .SqlDbType = SqlDbType.Int
            .Value = Format(DateTimePicker1.Value, "yyyyMMdd")
        End With
        With prmTmp03
            .ParameterName = "@NumFechaFin"
            .SqlDbType = SqlDbType.Int
            .Value = Format(DateTimePicker2.Value, "yyyyMMdd")
        End With
        With cmdTmp
            .Parameters.Add(prmTmp01)
            .Parameters.Add(prmTmp02)
            .Parameters.Add(prmTmp03)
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
            While dtrAgro2K.Read
                MSFlexGrid2.Rows = MSFlexGrid2.Rows + 1
                MSFlexGrid2.Row = MSFlexGrid2.Rows - 1
                MSFlexGrid2.Col = 0
                MSFlexGrid2.Text = dtrAgro2K.GetValue(0)
                MSFlexGrid2.Col = 1
                MSFlexGrid2.Text = dtrAgro2K.GetValue(1)
                MSFlexGrid2.Col = 2
                MSFlexGrid2.Text = dtrAgro2K.GetValue(2)
                MSFlexGrid2.Col = 3
                MSFlexGrid2.Text = dtrAgro2K.GetValue(3)
                MSFlexGrid2.Col = 4
                MSFlexGrid2.Text = dtrAgro2K.GetValue(4)
                MSFlexGrid2.Col = 5
                MSFlexGrid2.Text = dtrAgro2K.GetValue(5)
                MSFlexGrid2.Col = 6
                MSFlexGrid2.Text = dtrAgro2K.GetValue(6)
                MSFlexGrid2.Col = 7
                MSFlexGrid2.Text = dtrAgro2K.GetValue(7)
                MSFlexGrid2.Col = 8
                MSFlexGrid2.Text = dtrAgro2K.GetValue(8)
                MSFlexGrid2.Col = 9
                MSFlexGrid2.Text = dtrAgro2K.GetValue(9)
                MSFlexGrid2.Col = 10
                MSFlexGrid2.Text = dtrAgro2K.GetValue(10)
                MSFlexGrid2.Col = 11
                MSFlexGrid2.Text = dtrAgro2K.GetValue(11)
                MSFlexGrid2.Col = 12
                MSFlexGrid2.Text = dtrAgro2K.GetValue(12)
                MSFlexGrid2.Col = 13
                MSFlexGrid2.Text = dtrAgro2K.GetValue(13)
                MSFlexGrid2.Col = 14
                MSFlexGrid2.Text = dtrAgro2K.GetValue(14)
                MSFlexGrid2.Col = 15
                MSFlexGrid2.Text = dtrAgro2K.GetValue(15)
                MSFlexGrid2.Col = 16
                MSFlexGrid2.Text = dtrAgro2K.GetValue(16)
                MSFlexGrid2.Col = 17
                MSFlexGrid2.Text = dtrAgro2K.GetValue(17)
                MSFlexGrid2.Col = 18
                MSFlexGrid2.Text = dtrAgro2K.GetValue(18)
                MSFlexGrid2.Col = 19
                MSFlexGrid2.Text = dtrAgro2K.GetValue(19)
            End While
        Catch exc As Exception
            MsgBox(exc.Message, MsgBoxStyle.Critical, "Error en la Aplicación")
        Finally
            dtrAgro2K.Close()
            cmdTmp.Connection.Close()
            cnnAgro2K.Close()
        End Try
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub MenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem2.Click

        Dim objApp As Excel.Application
        Dim objBooks As Excel.Workbooks
        Dim objBook As Excel._Workbook
        Dim objSheets As Excel.Sheets
        Dim objSheet As Excel._Worksheet
        Dim strRange As Excel.Range
        Dim saRet(MSFlexGrid2.Rows, 20) As String
        Dim intFila As Integer, intColumna As Integer

        objApp = New Excel.Application
        objBooks = objApp.Workbooks
        objBook = objBooks.Add
        objSheets = objBook.Worksheets
        objSheet = objSheets(1)

        strRange = objSheet.Range("A1:Y1", Reflection.Missing.Value)
        strRange.Cells.Font.Bold = True
        strRange = objSheet.Range("A1", Reflection.Missing.Value)
        strRange = strRange.Resize(MSFlexGrid2.Rows, 20)
        For intFila = 0 To MSFlexGrid2.Rows - 1
            MSFlexGrid2.Row = intFila
            For intColumna = 0 To 19
                MSFlexGrid2.Col = intColumna
                saRet(intFila, intColumna) = MSFlexGrid2.Text
            Next intColumna
        Next intFila
        strRange.Value = saRet
        strRange.EntireColumn.AutoFit()
        objApp.Visible = True
        objApp.UserControl = True
        strRange = Nothing
        objSheet = Nothing
        objSheets = Nothing
        objBooks = Nothing

    End Sub

    Private Sub MenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MenuItem3.Click

        Me.Close()

    End Sub

    Private Sub ComboBox1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ComboBox1.KeyDown, DateTimePicker1.KeyDown, DateTimePicker2.KeyDown

        If e.KeyCode = Keys.Enter Then
            Select Case sender.name.ToString
                Case "ComboBox1" : DateTimePicker1.Focus()
                Case "DateTimePicker1" : DateTimePicker2.Focus()
                Case "DateTimePicker2" : ComboBox1.Focus()
            End Select
        End If

    End Sub

End Class
