Imports System.IO
Imports System.Configuration
Imports GVSoft.SistemaGerencial.Entidades
Imports GVSoft.SistemaGerencial.Utilidades
Imports GVSoft.SistemaGerencial.ReglaNegocio

Public Class frmExportarParametros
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
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbAgencias As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents Button2 As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbAgencias = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(86, 62)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(87, 37)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Exportar"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(240, 62)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(86, 37)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Salir"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(1, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 16)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "Agencia"
        '
        'cmbAgencias
        '
        Me.cmbAgencias.DisplayMember = "Text"
        Me.cmbAgencias.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbAgencias.FormattingEnabled = True
        Me.cmbAgencias.ItemHeight = 14
        Me.cmbAgencias.Location = New System.Drawing.Point(64, 27)
        Me.cmbAgencias.Name = "cmbAgencias"
        Me.cmbAgencias.Size = New System.Drawing.Size(378, 20)
        Me.cmbAgencias.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.cmbAgencias.TabIndex = 35
        '
        'frmExportarParametros
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
        Me.ClientSize = New System.Drawing.Size(494, 99)
        Me.Controls.Add(Me.cmbAgencias)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmExportarParametros"
        Me.Text = "frmExportarParametros"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region
    Private Shared sNombreMetodo As String = String.Empty
    Private Shared objError As SEError = New SEError()
    Private Shared sNombreClase As String = "frmExportarParametros"
    Private Sub frmExportarParametros_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Top = 0
        Me.Left = 0
        Try
            UbicarAgencia(lngRegUsuario)
            ObtieneAgencias()
            cmbAgencias.SelectedValue = lngRegAgencia

        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
    End Sub

    Sub ObtieneAgencias()
        Dim IndicaObtieneRegistro As Int16 = 0
        Try
            cmbAgencias.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            RNAgencias.CargarComboAgencias(cmbAgencias, lngRegUsuario)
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

    Private Sub frmExportarParametros_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click, Button2.Click
        Try
            If sender.name = "Button1" Then
                ProcesarArchivo()
            ElseIf sender.name = "Button2" Then
                Me.Close()
            End If
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try


    End Sub

    Sub ProcesarArchivo()

        'Dim strArchivo, strArchivo2, strClave As String
        Dim strArchivo As String = String.Empty
        Dim strArchivo2 As String = String.Empty
        Dim lsRutaArchivoWinRar As String = String.Empty
        Dim strClave As String = String.Empty
        Dim lsRustaArchivoZip As String = String.Empty
        Dim sr As System.IO.StreamWriter = Nothing
        Try
            strArchivo = ""
            Select Case intExportarModulo
                Case 2 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "clientes_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "clientes_" & Format(intAgenciaDefecto, "00")
                Case 3 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "clases_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "clases_" & Format(intAgenciaDefecto, "00")
                Case 4 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "subclases_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "subclases_" & Format(intAgenciaDefecto, "00")
                Case 5 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "unidades_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "unidades_" & Format(intAgenciaDefecto, "00")
                Case 6 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "empaques_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "empaques_" & Format(intAgenciaDefecto, "00")
                Case 7 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "proveedores_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "proveedores_" & Format(intAgenciaDefecto, "00")
                Case 8 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "productos_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "productos_" & Format(intAgenciaDefecto, "00")
                Case 9 : strArchivo = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "vendedores_" & Format(intAgenciaDefecto, "00") & ".txt" : strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosParametros").ToString() & "vendedores_" & Format(intAgenciaDefecto, "00")
            End Select
            If File.Exists(strArchivo) = True Then
                File.Delete(strArchivo)
            End If
            sr = New System.IO.StreamWriter(strArchivo)
            dtrAgro2K = Nothing
            dtrAgro2K = RNParametroEmpresa.ExportarParametros(intExportarModulo, SUConversiones.ConvierteAInt(cmbAgencias.SelectedValue), 0, 0)
            If dtrAgro2K IsNot Nothing Then
                While dtrAgro2K.Read
                    sr.WriteLine(dtrAgro2K.GetValue(0))
                End While
            End If
            sr.Flush()
            sr.Close()
            ' sr.Dispose()
            lsRutaArchivoWinRar = String.Empty
            lsRustaArchivoZip = String.Empty
            lsRustaArchivoZip = strArchivo2 & ".zip"
            lsRutaArchivoWinRar = strAppPath + "\winrar.exe"
            intIncr = 0
            'intIncr = Shell(strAppPath + "\winrar.exe a -afzip -ep """ & strArchivo2 & """.zip """ & strArchivo & """ ", AppWinStyle.NormalFocus, True)
            '  Dim zip As ZipArchive = ZipFile.Open(lsRustaArchivoZip, ZipArchiveMode.Create)
            '  ZipFile.CreateFromDirectory(strArchivo, lsRustaArchivoZip)
            ' zip.CreateEntryFromFile(strArchivo, Path.GetFileName(strArchivo), CompressionLevel.Fastest)
            'zip.Dispose()

            If Not SUFunciones.GeneraArchivoZip(strArchivo, lsRustaArchivoZip) Then
                MsgBox("No se pudo generar el archivo, favor validar", MsgBoxStyle.Critical, "Exportar Datos")
                Exit Sub
            End If
            If File.Exists(strArchivo) = True Then
                    File.Delete(strArchivo)
                End If


            MsgBox("Finalizó la exportación de los registros", MsgBoxStyle.Information, "Exportar Datos")
        Catch ex As Exception
            sNombreMetodo = (New System.Diagnostics.StackFrame().GetMethod().Name.Trim())
            objError.Clase = sNombreClase
            objError.Metodo = sNombreMetodo
            objError.descripcion = ex.Message.ToString()
            SULogs.EscribeLog(objError.Clase, sNombreMetodo, "", ex.Message.ToString(), EventLogEntryType.Error)
            SNError.IngresaError(objError)
            Throw ex
            Exit Sub
            Me.Cursor = Cursors.Default
            'MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error de Datos")
        End Try
        Me.Cursor = Cursors.Default

    End Sub

End Class
