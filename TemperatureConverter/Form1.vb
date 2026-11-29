Public Class Form1


    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click

        Dim temp, result As Double

        If Not Double.TryParse(txtInput.Text, temp) Then
            MessageBox.Show("Please enter a valid number.", "Error")
            Return
        End If

        Select Case cboConvert.SelectedIndex
            Case 0 : result = temp * 9 / 5 + 32
            Case 1 : result = (temp - 32) * 5 / 9
            Case 2 : result = temp + 273.15
            Case 3 : result = temp - 273.15
            Case 4 : result = (temp - 32) * 5 / 9 + 273.15
            Case 5 : result = (temp - 273.15) * 9 / 5 + 32
            Case Else
                Exit Select
        End Select

        lblResult.Text = "Result: " & Math.Round(result, 2).ToString()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtInput.Clear()
        lblResult.Text = "Result:"
        txtInput.Focus()
    End Sub
End Class
