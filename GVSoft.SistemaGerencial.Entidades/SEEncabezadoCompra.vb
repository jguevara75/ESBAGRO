Public Class SEEncabezadoCompra
    Private _registro As Int64
    Public Property registro() As Integer
        Get
            Return (_registro)
        End Get
        Set(ByVal value As Integer)
            _registro = value
        End Set
    End Property
    Private _numero As String
    Public Property numero() As String
        Get
            Return (_numero)
        End Get
        Set(ByVal value As String)
            _numero = value
        End Set
    End Property
    Private _numfechaing As Integer
    Public Property numfechaing() As Integer
        Get
            Return (_numfechaing)
        End Get
        Set(ByVal value As Integer)
            _numfechaing = value
        End Set
    End Property
    Private _fechaingreso As String
    Public Property fechaingreso() As String
        Get
            Return (_fechaingreso)
        End Get
        Set(ByVal value As String)
            _fechaingreso = value
        End Set
    End Property
    Private _FechaIngresoReg As DateTime
    Public Property FechaIngresoReg() As DateTime
        Get
            Return (_FechaIngresoReg)
        End Get
        Set(ByVal value As DateTime)
            _FechaIngresoReg = value
        End Set
    End Property
    Private _vendregistro As Integer
    Public Property vendregistro() As Integer
        Get
            Return (_vendregistro)
        End Get
        Set(ByVal value As Integer)
            _vendregistro = value
        End Set
    End Property
    Private _cliregistro As Integer
    Public Property cliregistro() As Integer
        Get
            Return (_cliregistro)
        End Get
        Set(ByVal value As Integer)
            _cliregistro = value
        End Set
    End Property
    Private _clinombre As String
    Public Property clinombre() As String
        Get
            Return (_clinombre)
        End Get
        Set(ByVal value As String)
            _clinombre = value
        End Set
    End Property
    Private _subtotal As Double
    Public Property subtotal() As Double
        Get
            Return (_subtotal)
        End Get
        Set(ByVal value As Double)
            _subtotal = value
        End Set
    End Property
    Private _SubTotalCosto As Double
    Public Property SubTotalCosto() As Double
        Get
            Return (_SubTotalCosto)
        End Get
        Set(ByVal value As Double)
            _SubTotalCosto = value
        End Set
    End Property
    Private _impuesto As Double
    Public Property impuesto() As Double
        Get
            Return (_impuesto)
        End Get
        Set(ByVal value As Double)
            _impuesto = value
        End Set
    End Property
    Private _retencion As Double
    Public Property retencion() As Double
        Get
            Return (_retencion)
        End Get
        Set(ByVal value As Double)
            _retencion = value
        End Set
    End Property
    Private _total As Double
    Public Property total() As Double
        Get
            Return (_total)
        End Get
        Set(ByVal value As Double)
            _total = value
        End Set
    End Property
    Private _userregistro As Integer
    Public Property userregistro() As Integer
        Get
            Return (_userregistro)
        End Get
        Set(ByVal value As Integer)
            _userregistro = value
        End Set
    End Property
    Private _agenregistro As Integer
    Public Property agenregistro() As Integer
        Get
            Return (_agenregistro)
        End Get
        Set(ByVal value As Integer)
            _agenregistro = value
        End Set
    End Property
    Private _status As Integer
    Public Property status() As Integer
        Get
            Return (_status)
        End Get
        Set(ByVal value As Integer)
            _status = value
        End Set
    End Property
    Private _impreso As Integer
    Public Property impreso() As Integer
        Get
            Return (_impreso)
        End Get
        Set(ByVal value As Integer)
            _impreso = value
        End Set
    End Property
    Private _deptregistro As Integer
    Public Property deptregistro() As Integer
        Get
            Return (_deptregistro)
        End Get
        Set(ByVal value As Integer)
            _deptregistro = value
        End Set
    End Property
    Private _negregistro As Integer
    Public Property negregistro() As Integer
        Get
            Return (_negregistro)
        End Get
        Set(ByVal value As Integer)
            _negregistro = value
        End Set
    End Property
    Private _tipoCompra As Integer
    Public Property tipoCompra() As Integer
        Get
            Return (_tipoCompra)
        End Get
        Set(ByVal value As Integer)
            _tipoCompra = value
        End Set
    End Property
    Private _diascredito As Integer
    Public Property diascredito() As Integer
        Get
            Return (_diascredito)
        End Get
        Set(ByVal value As Integer)
            _diascredito = value
        End Set
    End Property
    Private _tipocambio As Double
    Public Property tipocambio() As Double
        Get
            Return (_tipocambio)
        End Get
        Set(ByVal value As Double)
            _tipocambio = value
        End Set
    End Property
    Private _numfechaanul As Integer
    Public Property numfechaanul() As Integer
        Get
            Return (_numfechaanul)
        End Get
        Set(ByVal value As Integer)
            _numfechaanul = value
        End Set
    End Property
    Private _NumeroArqueo As Integer
    Public Property NumeroArqueo() As Integer
        Get
            Return (_NumeroArqueo)
        End Get
        Set(ByVal value As Integer)
            _NumeroArqueo = value
        End Set
    End Property
    Private _Direccion As String
    Public Property Direccion() As String
        Get
            Return (_Direccion)
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property
    Private _Ruc As String
    Public Property Ruc() As String
        Get
            Return (_Ruc)
        End Get
        Set(ByVal value As String)
            _Ruc = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(ByVal pvbigintRegistro As Integer, ByVal pvsNumero As String,
                    ByVal pvnNumfechaing As Integer, ByVal pvsFechaingreso As String,
                    ByVal pvdFechaIngresoReg As DateTime, ByVal pvnVendregistro As Integer,
                    ByVal pvnCliregistro As Integer, ByVal pvsClinombre As String,
                    ByVal pvnSubtotal As Double, ByVal pvnSubTotalCosto As Double,
                    ByVal pvnImpuesto As Double, ByVal pvnRetencion As Double,
                    ByVal pvnTotal As Double, ByVal pvnUserregistro As Integer,
                    ByVal pvnAgenregistro As Integer, ByVal pvnStatus As Integer,
                    ByVal pvnImpreso As Integer, ByVal pvnDeptregistro As Integer,
                    ByVal pvnNegregistro As Integer, ByVal pvnTipoCompra As Integer,
                    ByVal pvnDiascredito As Integer, ByVal pvnTipocambio As Double,
                    ByVal pvnNumfechaanul As Integer, ByVal pvnNumeroArqueo As Integer,
                    ByVal pvsDireccion As String, ByVal pvsRuc As String)

        _registro = pvbigintRegistro
        _numero = pvsNumero
        _numfechaing = pvnNumfechaing
        _fechaingreso = pvsFechaingreso
        _FechaIngresoReg = pvdFechaIngresoReg
        _vendregistro = pvnVendregistro
        _cliregistro = pvnCliregistro
        _clinombre = pvsClinombre
        _subtotal = pvnSubtotal
        _SubTotalCosto = pvnSubTotalCosto
        _impuesto = pvnImpuesto
        _retencion = pvnRetencion
        _total = pvnTotal
        _userregistro = pvnUserregistro
        _agenregistro = pvnAgenregistro
        _status = pvnStatus
        _impreso = pvnImpreso
        _deptregistro = pvnDeptregistro
        _negregistro = pvnNegregistro
        _tipoCompra = pvnTipoCompra
        _diascredito = pvnDiascredito
        _tipocambio = pvnTipocambio
        _numfechaanul = pvnNumfechaanul
        _NumeroArqueo = pvnNumeroArqueo
        _Direccion = pvsDireccion
        _Ruc = pvsRuc
    End Sub
End Class

