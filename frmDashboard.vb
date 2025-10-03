Public Class frmDashboard
    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub lblStudent_Click(sender As Object, e As EventArgs) Handles lblStudent.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        With frmStudentList
            .TopLevel = False
            Panel5.Controls.Add(frmStudentList)
            .Loadrecords()
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        With frmPaymentList
            .TopLevel = False
            Panel5.Controls.Add(frmPaymentList)
            .LoadRecords()
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click
        With frmAY
            .TopLevel = False
            Panel5.Controls.Add(frmAY)
            .LoadAY()
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
        With frmBillingList
            .TopLevel = False
            Panel5.Controls.Add(frmBillingList)
            .LoadRecords()
            .BringToFront()
            .Show()
        End With
    End Sub
End Class