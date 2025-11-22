Module patients
    Public Structure Patient
        Dim code As Integer
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
    End Structure
    Public listePatients As List(Of Patient)
    Public Sub ajouterPatient(p As Patient)
        If listePatients Is Nothing Then
            listePatients = New List(Of Patient)
        End If
        p.code = listePatients.Count
        listePatients.Add(p)

    End Sub


End Module
