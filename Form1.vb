Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' 1. Fetch current live values inside the click event
        Dim itemName As String = item.Text
        Dim itemQty As String = qty.Text
        Dim itemPrice As String = price.Text

        ' 2. Check each text box individually using VB.NET "OrElse"
        If String.IsNullOrWhiteSpace(itemName) OrElse
           String.IsNullOrWhiteSpace(itemQty) OrElse
           String.IsNullOrWhiteSpace(itemPrice) Then

            MessageBox.Show("Please fill out all fields first!", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            ' 3. Construct the message string only after validating the data
            Dim message As String = "Item Name: " & itemName & Environment.NewLine &
                                    "Quantity: " & itemQty & Environment.NewLine &
                                    "Price: " & itemPrice

            ' 4. Open the popup window
            MessageBox.Show(message, "Form Data Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class
