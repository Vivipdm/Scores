'Viana Porrata-Doria Morales
'vporrata@purdue.edu
'CNIT 175 - InLab09
'

Public Class Form1
    ' Dynamic arrays Module level declarations
    Dim names() As String = {} 'Create empty array to store names
    Dim scores() As Integer = {} 'Create empty array to store scores
    ' Last index (starts empty)
    Dim lastIndex As Integer = -1 'keeps track of the last used position. -1 means empty.
    'General Procedure Display Message
    Private Sub DisplayMessageOK(msg As String)
        MessageBox.Show(msg, Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'shows a message box with the provided message, the form's title, an OK button, and an information icon.
    End Sub
    'Clear input fields
    Private Sub ClearInput()
        txtName.Clear()  'clears the name
        txtScore.Clear() 'clears the score
        txtName.Focus()  'sets the focus back to the name textbox for the next entry.
    End Sub
    'Validate input data
    Private Function ValidateData() As Boolean
        Dim score As Integer                                    'Creates a variable to hold the score.
        If txtName.Text.Trim() = "" Then                        'Checks if the name box is empty.
            DisplayMessageOK("Name cannot be empty.")           'Shows an error message.
            txtName.Focus()                                     'Moves cursor to Name box.
            Return False                                        'Stops the function and returns False.
        End If
        If Not Integer.TryParse(txtScore.Text, score) Then
            DisplayMessageOK("Score must be a whole number.")   'Shows an error message.
            txtScore.Focus()                                    'Moves cursor to Score box.
            Return False                                        'Stops the function and returns False.
        End If
        If score < 0 Or score > 100 Then
            DisplayMessageOK("Score must be between 0 and 100.")
            txtScore.Focus()
            Return False
        End If
        Return True
    End Function
    'Enter Button
    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        If Not ValidateData() Then Exit Sub
        lastIndex += 1
        ReDim Preserve names(lastIndex)
        ReDim Preserve scores(lastIndex)
        names(lastIndex) = txtName.Text.Trim()
        scores(lastIndex) = CInt(txtScore.Text)
        ClearInput()
    End Sub
    'Display Button
    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click
        If lastIndex = -1 Then
            DisplayMessageOK("Array is empty.")
            Exit Sub
        End If
        lstOutput.Items.Clear()
        For i As Integer = 0 To lastIndex
            lstOutput.Items.Add(names(i).PadRight(20) & scores(i).ToString())
        Next
    End Sub
    'Count > 90 Button
    Private Sub btnCount90_Click(sender As Object, e As EventArgs) Handles btnCount90.Click
        If lastIndex = -1 Then
            DisplayMessageOK("Array is empty.")
            Exit Sub
        End If
        lstOutput.Items.Clear()

        Dim count As Integer = 0
        For i As Integer = 0 To lastIndex
            If scores(i) > 90 Then
                count += 1
            End If
        Next
        lstOutput.Items.Add("Number of students scoring > 90: " & count)
    End Sub
    'Score > 60 Button
    Private Sub btnScore60_Click(sender As Object, e As EventArgs) Handles btnScore60.Click
        If lastIndex = -1 Then
            DisplayMessageOK("Array is empty.")
            Exit Sub
        End If
        lstOutput.Items.Clear()

        Dim found As Boolean = False
        For i As Integer = 0 To lastIndex
            If scores(i) > 60 Then
                lstOutput.Items.Add(names(i).PadRight(15) & scores(i))
                found = True
            End If
        Next
        If Not found Then
            DisplayMessageOK("No scores greater than 60 found.")
        End If
    End Sub
    'A* Button
    Private Sub btnAstar_Click(sender As Object, e As EventArgs) Handles btnA.Click
        If lastIndex = -1 Then
            DisplayMessageOK("Array is empty.")
            Exit Sub
        End If
        lstOutput.Items.Clear()
        Dim found As Boolean = False
        For i As Integer = 0 To lastIndex
            If names(i).ToUpper().StartsWith("A") Then
                lstOutput.Items.Add(names(i).PadRight(15) & scores(i))
                found = True
            End If
        Next
        If Not found Then
            DisplayMessageOK("No names starting with A found.")
        End If
    End Sub
    'Exit Button
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class