Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class Form1

    Private connectionString As String = "Server=localhost;Database=musicstudio_db;Uid=root;Pwd=root;"

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        If String.IsNullOrEmpty(txtboxTrackTitle.Text) Or String.IsNullOrEmpty(txtboxArtist.Text) Then
            MessageBox.Show("Please fill Track Title, Artist, and ComboBox.")
            Return
        End If

        Dim query As String = "INSERT INTO tracks_tbl (Title, Artist, Genre, Duration, is_deleted) VALUES (@Title, @Artist, @Genre, @Duration, 0)"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Title", txtboxTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@Artist", txtboxArtist.Text)
                    cmd.Parameters.AddWithValue("@Genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@Duration", txtDuration.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Record added successfully!")
                ClearFields()
                BtnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error adding record: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub BtnRead_Click(sender As Object, e As EventArgs) Handles BtnRead.Click
        Dim query As String = "SELECT Id, Title, Artist, Genre, Duration FROM tracks_tbl WHERE is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                DataGridView1.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        If String.IsNullOrEmpty(txtboxID.Text) Or String.IsNullOrEmpty(txtboxTrackTitle.Text) Or String.IsNullOrEmpty(txtboxArtist.Text) Then
            MessageBox.Show("Please fill ID, Track Title, Artist, and Genre.")
            Return
        End If

        Dim query As String = "UPDATE tracks_tbl SET Title = @Title, Artist = @Artist, Genre = @genre, Duration = @Duration WHERE Id = @Id AND is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtboxID.Text))
                    cmd.Parameters.AddWithValue("@Title", txtboxTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@Artist", txtboxArtist.Text)
                    cmd.Parameters.AddWithValue("@Genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@Duration", txtDuration.Text)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Record updated successfully!")
                    Else
                        MessageBox.Show("No record found with that ID.")
                    End If
                End Using
                ClearFields()
                BtnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error updating record: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If String.IsNullOrEmpty(txtboxID.Text) Then
            MessageBox.Show("Please enter ID to delete.")
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo) = DialogResult.No Then
            Return
        End If

        Dim query As String = "UPDATE tracks_tbl SET is_deleted = 1 WHERE Id = @Id AND is_deleted = 0"
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtboxID.Text))
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Record deleted successfully!")
                    Else
                        MessageBox.Show("No record found with that ID.")
                    End If
                End Using
                ClearFields()
                BtnRead_Click(Nothing, Nothing) ' Refresh grid
            Catch ex As Exception
                MessageBox.Show("Error deleting record: " & ex.Message)
            End Try
        End Using
    End Sub
    Public Sub ClearFields()
        txtboxID.Clear()
        txtboxTrackTitle.Clear()
        txtboxArtist.Clear()
        cmbGenre.ResetText()
        txtDuration.Clear()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtboxID.Text = row.Cells("Id").Value.ToString()
            txtboxTrackTitle.Text = row.Cells("Title").Value.ToString()
            txtboxArtist.Text = row.Cells("Artist").Value.ToString()
            cmbGenre.Text = row.Cells("Genre").Value.ToString()
            txtDuration.Text = row.Cells("Duration").Value.ToString()
        End If
    End Sub


End Class
