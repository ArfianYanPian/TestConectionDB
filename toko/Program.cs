using System.Data;

// ============ HELPER: Tampilkan Data ============
void showData(DataTable dt)
{
    for (int i = 0; i < dt.Rows.Count; i++)
    {
        Console.Write((i + 1) + ". ");
        Console.Write(dt.Rows[i]["nama"] + ", ");
        Console.Write(dt.Rows[i]["email"] + ", ");
        Console.Write(dt.Rows[i]["no_hp"] + ", ");
        Console.WriteLine(dt.Rows[i]["alamat"]);
    }
}

// ============ SELECT ============
Console.WriteLine("=== SELECT ===");
DataTable dt = SqlDBHelper.contohSelect();
showData(dt);
Console.ReadLine();

// ============ INSERT ============
Console.WriteLine("=== INSERT ===");
bool ok = SqlDBHelper.contohInsert("Wahyu", "wahyu@gmail.com", "0818181881", "Jakarta");
Console.WriteLine(ok ? "Insert berhasil" : "Insert gagal");
dt = SqlDBHelper.contohSelect();
showData(dt);
Console.ReadLine();

// ============ UPDATE ============
Console.WriteLine("=== UPDATE ===");
int idPerson = 1; // sesuaikan dengan id yang ada di tabel
ok = SqlDBHelper.contohUpdate(idPerson, "Asep Sunarya", "asep@gmail.com", "0812345678", "Bandung");
Console.WriteLine(ok ? "Update berhasil" : "Update gagal");
dt = SqlDBHelper.contohSelect();
showData(dt);
Console.ReadLine();

// ============ DELETE ============
Console.WriteLine("=== DELETE ===");
ok = SqlDBHelper.contohDelete(idPerson);
Console.WriteLine(ok ? "Delete berhasil" : "Delete gagal");
dt = SqlDBHelper.contohSelect();
showData(dt);
Console.ReadLine();