using System.Security.Cryptography.X509Certificates;
siswa siswaobj = new siswa("pat", "patpat@gmail.com", "113333", "siswa", "XPG1");
guru guruobj = new guru("letik", "letik@gmail.com", "333333", "guru", "Allrole");

siswaobj.Tampilkaninfo();
siswaobj.SubmitTugas();

Console.WriteLine();

guruobj.Tampilkaninfo();
guruobj.NilaiTugas();

public class user
{
    public string nama;
    public string email;
    public string password;
    public string role;

    public user(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }

    public void Tampilkaninfo()
    {
        Console.WriteLine( $"Nama: {nama} | Role: {role}");
    }
}

class siswa : user
{
    public string Classname;
    public siswa(string nama, string email, string password, string role, string Classname) : base(nama, email, password, role)
    {
        Classname = Classname;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"{nama} dari kelas {Classname} sudah mengumpulkan tugas");
    }

}

class guru : user
{
    public string mapel;

    public guru(string nama, string email, string password, string role, string mapel) : base (nama, email, password, role)
    {
        mapel = mapel;
    }
    
    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {nama} telah menilai semua tugas {mapel}");
    }
}