Imports System.Data
Imports Microsoft.Practices.EnterpriseLibrary.Data
Imports Microsoft.Practices.EnterpriseLibrary.Common

    Public Class Coneccion

        ''' <summary>
        ''' Crea un Objecto Database
        ''' </summary>
        ''' <retorna>Un Objecto base de datos</retorna>
        Public Shared Function CrearObjectoBaseDatos() As Database
            Dim dbSistemaGerencial As Database = DatabaseFactory.CreateDatabase("SistemaGerencial")
            Return dbSistemaGerencial
        End Function

    End Class
