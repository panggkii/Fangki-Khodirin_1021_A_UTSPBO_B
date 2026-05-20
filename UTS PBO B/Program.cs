//Encapsulasi
class pesanankopi
{

    //atribut private
    private string namaPelanggan;
    private int nomorAntrian;
    private string menuKopi;

    //getter setter
    public void setNamaPelanggan(string namaPelanggan)
    {
        this.namaPelanggan = namaPelanggan;
    }
    public string getNamaPelanggan()
    {
        return namaPelanggan;
    }
    public int getNomorAntrian()
    {
        return nomorAntrian;
    }
    public void setMenuKopi(string menuKopi)
    {
        this.menuKopi = menuKopi;
    }

    public string getMenuKopi()
    {
        return menuKopi;
    }
}
