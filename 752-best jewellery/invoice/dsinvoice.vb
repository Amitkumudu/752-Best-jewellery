

Partial Public Class dsinvoice
    Partial Public Class rptsessionDataTable
        Private Sub rptsessionDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.codeColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class

    Partial Public Class dt_paymodeDataTable
        Private Sub dt_paymodeDataTable_dt_paymodeRowChanging(sender As Object, e As dt_paymodeRowChangeEvent) Handles Me.dt_paymodeRowChanging

        End Sub

    End Class
End Class
