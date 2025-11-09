Imports System.IO
Imports System.Configuration
Imports GVSoft.SistemaGerencial.Utilidades

Public Class frmExportarCuadreCaja

    Private Sub frmExportarCuadreCaja_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DPFechaInicio.Value = Now
    End Sub

    Private Sub frmExportarCuadreCaja_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        ElseIf e.KeyCode = Keys.F3 Then
            Procesar()
        End If
    End Sub

    Sub Procesar()

        Me.Cursor = Cursors.WaitCursor
        Dim intCantidad, intContador, intNumFechaInicio, intNumFechaFin As Integer
        Dim strArchivo, strArchivo2, strClave As String
        Dim lsRustaArchivoZip As String = String.Empty
        ProgressBar1.Focus()
        intCantidad = 0
        intContador = 0
        intNumFechaInicio = 0
        intNumFechaInicio = Format(DPFechaInicio.Value, "yyyyMMdd")
        intNumFechaFin = 0
        intNumFechaFin = Format(DPFechaFin.Value, "yyyyMMdd")
        strQuery = ""
        If cnnAgro2K.State = ConnectionState.Open Then
            cnnAgro2K.Close()
        End If

        cnnAgro2K.Open()
        cmdAgro2K.Connection = cnnAgro2K
        strQuery = ""
        strQuery = "exec VerificaRegistrosAExportarCuadre " & intNumFechaInicio & "," & intNumFechaFin & "," & lngAgenRegExp
        cmdAgro2K.CommandText = strQuery
        dtrAgro2K = cmdAgro2K.ExecuteReader
        While dtrAgro2K.Read
            If IsDBNull(dtrAgro2K.GetValue(0)) = False Then
                intCantidad = dtrAgro2K.GetValue(0)
            End If
        End While
        dtrAgro2K.Close()
        strNombreArchivo = ""
        If intCantidad <> 0 Then
            ProgressBar1.Minimum = 0
            ProgressBar1.Maximum = intCantidad
            ProgressBar1.Value = 0
            strQuery = ""
            strQuery = " exec spConsultaCuadreAExportar " & intNumFechaInicio & "," & intNumFechaFin & "," & lngAgenRegExp
            cmdAgro2K.CommandText = strQuery
            strClave = ""
            strClave = "Agro2K_2008"
            strArchivo = ""
            strArchivo = ConfigurationManager.AppSettings("RutaArchivosArqueos").ToString() & "CuadreCaja_" & Format(intAgenciaDefecto, "00") & "_" & Format(DPFechaInicio.Value, "yyyyMMdd") & "_" & Format(DPFechaFin.Value, "yyyyMMdd") & ".txt"
            strArchivo2 = ConfigurationManager.AppSettings("RutaArchivosArqueos").ToString() & "CuadreCaja_" & Format(intAgenciaDefecto, "00") & "_" & Format(DPFechaInicio.Value, "yyyyMMdd") & "_" & Format(DPFechaFin.Value, "yyyyMMdd")
            Dim sr As New System.IO.StreamWriter(ConfigurationManager.AppSettings("RutaArchivosArqueos").ToString() & "CuadreCaja_" & Format(intAgenciaDefecto, "00") & "_" & Format(DPFechaInicio.Value, "yyyyMMdd") & "_" & Format(DPFechaFin.Value, "yyyyMMdd") & ".txt")
            'Dim sr2 As New System.IO.StreamWriter(ConfigurationSettings.AppSettings("RutaArchivos").ToString() & "CuadreCaja_" & Format(intAgenciaDefecto, "00") & "_" & Format(DPFechaInicio.Value, "yyyyMMdd") & "_" & Format(DPFechaFin.Value, "yyyyMMdd") & ".zip")
            dtrAgro2K = cmdAgro2K.ExecuteReader
            While dtrAgro2K.Read
                ProgressBar1.Value = ProgressBar1.Value + 1
                'sr.WriteLine(dtrAgro2K.GetValue(0) & "|" & Trim(dtrAgro2K.GetValue(1)) & "|" & dtrAgro2K.GetValue(2) & "|" & Trim(dtrAgro2K.GetValue(3)) & "|" & Trim(dtrAgro2K.GetValue(4)) & "|" & Trim(dtrAgro2K.GetValue(5)) & "|" & Trim(dtrAgro2K.GetValue(6)) & "|" & dtrAgro2K.GetValue(7) & "|" & dtrAgro2K.GetValue(8) & "|" & dtrAgro2K.GetValue(9) & "|" & dtrAgro2K.GetValue(10) & "|" & Trim(dtrAgro2K.GetValue(11)) & "|" & dtrAgro2K.GetValue(12) & "|" & dtrAgro2K.GetValue(13) & "|" & dtrAgro2K.GetValue(14) & "|" & dtrAgro2K.GetValue(15) & "|" & dtrAgro2K.GetValue(16) & "|" & dtrAgro2K.GetValue(17) & "|" & Trim(dtrAgro2K.GetValue(18)) & "|" & Trim(dtrAgro2K.GetValue(19)) & "|" & dtrAgro2K.GetValue(20) & "|" & dtrAgro2K.GetValue(21) & "|" & dtrAgro2K.GetValue(22) & "|" & dtrAgro2K.GetValue(23) & "|" & dtrAgro2K.GetValue(24) & "|" & dtrAgro2K.GetValue(25) & "|" & dtrAgro2K.GetValue(26) & "|" & dtrAgro2K.GetValue(27) & "|" & dtrAgro2K.GetValue(28) & "|" & dtrAgro2K.GetValue(29))
                sr.WriteLine(dtrAgro2K.Item("IdCuadre") & "|" & Trim(dtrAgro2K.Item("IdMoneda")) & "|" & dtrAgro2K.Item("IdUsuario") & "|" & Trim(dtrAgro2K.Item("IdSucursal")) & "|" & Trim(dtrAgro2K.Item("NumeroCuadre")) & "|" & dtrAgro2K.Item("FechaInicioCuadre") & "|" & _
                             Trim(dtrAgro2K.Item("FechaInicioCuadreNum")) & "|" & Trim(dtrAgro2K.Item("FechaCuadreFin")) & "|" & Trim(dtrAgro2K.Item("FechaCuadreFinNum")) & "|" & dtrAgro2K.Item("FacturaCreditoInicial") & "|" & _
                             dtrAgro2K.Item("FacturaCreditoFinal") & "|" & dtrAgro2K.Item("FacturaContadoInicial") & "|" & dtrAgro2K.Item("FacturaContadoFinal") & "|" & Trim(dtrAgro2K.Item("ReciboInicialCredito")) & "|" & _
                             dtrAgro2K.Item("ReciboFinalCredito") & "|" & dtrAgro2K.Item("ReciboInicialDebito") & "|" & dtrAgro2K.Item("ReciboFinalDebito") & "|" & dtrAgro2K.Item("SaldoInicial") & "|" & dtrAgro2K.Item("MontoTotalVentas") & "|" & _
                             dtrAgro2K.Item("MontoTotalRecibos") & "|" & Trim(dtrAgro2K.Item("MontoGastos")) & "|" & Trim(dtrAgro2K.Item("MontoDepositos")) & "|" & dtrAgro2K.Item("MontoTotalDineroCaja") & "|" & dtrAgro2K.Item("MontoTotalIngreso") & "|" & _
                             dtrAgro2K.Item("MontoTotalEgreso") & "|" & dtrAgro2K.Item("SaldoFinal") & "|" & dtrAgro2K.Item("Tasa") & "|" & quitarSaltosLinea(dtrAgro2K.Item("Observacion")) & "|" & dtrAgro2K.Item("IdEstado") & "|" & dtrAgro2K.Item("FechaModifica") & "|" & _
                             dtrAgro2K.Item("FechaModificaNum") & "|" & dtrAgro2K.Item("FechaAnula") & "|" & dtrAgro2K.Item("FechaAnulaNum") & "|" & dtrAgro2K.Item("FechaIngreso") & "|" & dtrAgro2K.Item("FechaIngresoNum") & "|" & _
                             dtrAgro2K.Item("IdUsuarioIngresa") & "|" & dtrAgro2K.Item("IdUsuarioModifica") & "|" & dtrAgro2K.Item("IdUsuarioAnula") & "|" & dtrAgro2K.Item("IdUltimoCuadre") & "|" & dtrAgro2K.Item("NumeroDocumento") & "|" & _
                             dtrAgro2K.Item("MontoTotalDocumento") & "|" & dtrAgro2K.Item("IdTipoDocumento") & "|" & dtrAgro2K.Item("FechaDocumento") & "|" & dtrAgro2K.Item("FechaDocumentoNum") & "|" & dtrAgro2K.Item("IdUsuarioDocumento") & "|" & _
                             dtrAgro2K.Item("IdEstadoDocumento") & "|" & dtrAgro2K.Item("IdMonedaC") & "|" & dtrAgro2K.Item("DenC_500") & "|" & dtrAgro2K.Item("CantC_500") & "|" & dtrAgro2K.Item("DenC_200") & "|" & _
                             dtrAgro2K.Item("CantC_200") & "|" & dtrAgro2K.Item("DenC_100") & "|" & dtrAgro2K.Item("CantC_100") & "|" & dtrAgro2K.Item("DenC_50") & "|" & dtrAgro2K.Item("CantC_50") & "|" & dtrAgro2K.Item("DenC_20") & "|" & _
                             dtrAgro2K.Item("CantC_20") & "|" & dtrAgro2K.Item("DenC_10") & "|" & dtrAgro2K.Item("CantC_10") & "|" & dtrAgro2K.Item("DenC_5") & "|" & dtrAgro2K.Item("CantC_5") & "|" & dtrAgro2K.Item("DenC_1") & "|" & _
                             dtrAgro2K.Item("CantC_1") & "|" & dtrAgro2K.Item("DenC_050") & "|" & dtrAgro2K.Item("CantC_050") & "|" & dtrAgro2K.Item("DenC_025") & "|" & dtrAgro2K.Item("CantC_025") & "|" & dtrAgro2K.Item("DenC_010") & "|" & _
                             dtrAgro2K.Item("CantC_010") & "|" & dtrAgro2K.Item("DenC_005") & "|" & dtrAgro2K.Item("CantC_005") & "|" & dtrAgro2K.Item("DenC_001") & "|" & dtrAgro2K.Item("CantC_001") & "|" & dtrAgro2K.Item("IdMonedaD") & "|" & _
                             dtrAgro2K.Item("DenD_100") & "|" & dtrAgro2K.Item("CantD_100") & "|" & dtrAgro2K.Item("DenD_50") & "|" & dtrAgro2K.Item("CantD_50") & "|" & dtrAgro2K.Item("DenD_20") & "|" & dtrAgro2K.Item("CantD_20") & "|" & _
                             dtrAgro2K.Item("DenD_10") & "|" & dtrAgro2K.Item("CantD_10") & "|" & dtrAgro2K.Item("DenD_5") & "|" & dtrAgro2K.Item("CantD_5") & "|" & dtrAgro2K.Item("DenD_1") & "|" & dtrAgro2K.Item("CantD_1") & "|" & _
                             dtrAgro2K.Item("DenD_050") & "|" & dtrAgro2K.Item("CantD_050") & "|" & dtrAgro2K.Item("DenD_010") & "|" & dtrAgro2K.Item("CantD_010") & "|" & dtrAgro2K.Item("HoraInicioCuadre") & "|" & dtrAgro2K.Item("HoraCuadreFin") & "|" & _
                             dtrAgro2K.Item("HoraModifica") & "|" & dtrAgro2K.Item("HoraAnula") & "|" & dtrAgro2K.Item("HoraIngreso") & "|" & dtrAgro2K.Item("HoraDocumento") & "|" & dtrAgro2K.Item("OtrosIngresos") & "|" & dtrAgro2K.Item("SobranteCaja"))
            End While
            'dtrAgro2K.Item("IdEstadoDocumento") & "|" & dtrAgro2K.Item("IdCuadreDM") & "|" & dtrAgro2K.Item("IdMonedaC") & "|" & dtrAgro2K.Item("DenC_500") & "|" & dtrAgro2K.Item("CantC_500") & "|" & dtrAgro2K.Item("DenC_200") & "|" & _
            sr.Close()
            'sr2.Close()
            dtrAgro2K.Close()
            cmdAgro2K.Connection.Close()
            cnnAgro2K.Close()
            intIncr = 0
            Try
                'intIncr = Shell(strAppPath + "\winrar.exe a -afzip -ep -p""" & strClave & """ """ & strArchivo2 & """.zip """ & strArchivo & """ ", AppWinStyle.NormalFocus, True)
                'intIncr = Shell(strAppPath + "\winrar.exe a -afzip -ep """ & strArchivo2 & """.zip """ & strArchivo & """ ", AppWinStyle.NormalFocus, True)
                'intIncr = Shell(strAppPath + "\winrar.exe a -afzip -ep """ & strArchivo2 & """.zip """ & strArchivo & """ ", AppWinStyle.NormalFocus, True)
                lsRustaArchivoZip = String.Empty
                lsRustaArchivoZip = strArchivo2 & ".zip"

                If Not SUFunciones.GeneraArchivoZip(strArchivo, lsRustaArchivoZip) Then
                    MsgBox("No se pudo generar el archivo, favor validar", MsgBoxStyle.Critical, "Exportar Datos")
                    Exit Sub
                End If

                If File.Exists(strArchivo) = True Then
                    File.Delete(strArchivo)
                End If
            Catch exx As Exception
                MsgBox(exx.Message.ToString)
                Me.Cursor = Cursors.Default
                Exit Sub
            End Try
        Else
            MsgBox("No hay Cierres de Cajas que exportar para el día solicitado.", MsgBoxStyle.Information, "Error en Solicitud")
            cmdAgro2K.Connection.Close()
            cnnAgro2K.Close()
            ProgressBar1.Value = 0
            Me.Cursor = Cursors.Default
            Exit Sub
        End If
        MsgBox("Finalizo el proceso de exportación de Cuadre de Caja", MsgBoxStyle.Information, "Proceso Finalizado")
        ProgressBar1.Value = 0
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub cmdProcesar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProcesar.Click
        Procesar()
    End Sub

    Private Sub cmdiSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdiSalir.Click
        Me.Close()
    End Sub

End Class