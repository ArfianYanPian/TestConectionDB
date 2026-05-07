using Npgsql;
using System.Data;

public class SqlDBHelper
{
    static public DataTable contohSelect()
    {
        NpgsqlConnection connection = new NpgsqlConnection();
        string constr = "Server=localhost;Port=5432;User Id=postgres;Password=190727;Database=toko;";
        connection.ConnectionString = constr;
        DataTable dt = new DataTable();
        try
        {
            connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = connection;
            string StrSql = "select * from users.person";
            cmd.CommandText = StrSql; // 
            cmd.CommandType = CommandType.Text;
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            da.Fill(dt);
            cmd.Dispose();
            connection.Close();
        }
        catch (Exception ex) { }
        return dt;
    }

    static public bool contohInsert(string nama, string email, string noHp, string alamat)
    {
        NpgsqlConnection connection = new NpgsqlConnection();
        string constr = "Server=localhost;Port=5432;User Id=postgres;Password=190727;Database=toko;";
        connection.ConnectionString = constr;
        DataTable dt = new DataTable();
        string query = "insert into users.person (nama,email, no_hp,alamat) values ('{0}','{1}','{2}','{3}');";
        query = string.Format(query, nama, email, noHp, alamat);
        try
        {
            connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = connection;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connection.Close();
        }
        catch (Exception ex)
        {
            return false;
        }
        return true;
    }

    static public bool contohUpdate(int IdPerson, string nama, string email, string noHp, string alamat)
    {
        NpgsqlConnection connection = new NpgsqlConnection();
        string constr = "Server=localhost;Port=5432;User Id=postgres;Password=190727;Database=toko;";
        connection.ConnectionString = constr;
        DataTable dt = new DataTable();
        string query = @"update users.person set nama = '{0}',
                                email = '{1}', 
                                no_hp = '{2}',
                                alamat = '{3}' 
                                where id_person = {4};";
        query = string.Format(query, nama, email, noHp,
            alamat, IdPerson);
        try
        {
            connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = connection;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connection.Close();
        }
        catch (Exception ex)
        {
            return false;
        }
        return true;
    }

    static public bool contohDelete(int IdPerson)
    {
        NpgsqlConnection connection = new NpgsqlConnection();
        string constr = "Server=localhost;Port=5432;User Id=postgres;Password=190727;Database=toko;";
        connection.ConnectionString = constr;
        DataTable dt = new DataTable();
        string query = "DELETE FROM users.person where id_person = {0}::integer;;";
        query = string.Format(query, IdPerson);
        try
        {
            connection.Open();
            NpgsqlCommand cmd = new NpgsqlCommand();
            cmd.Connection = connection;
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connection.Close();
        }
        catch (Exception ex)
        {
            return false;
        }
        return true;
    }

}