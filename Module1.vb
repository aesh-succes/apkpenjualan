Module Module1
    Public Da As OdbcDataAdapter
    Public Ds As DataSet
    Public Str As String
    Public Conn As New OdbcConnection("DSN=dsn_penjualan-Ardhina")

    Public Sub koneksi()
        If Conn.State = ConnectionState.Closed Then
            Conn.Open()
        End If
    End Sub





End Module