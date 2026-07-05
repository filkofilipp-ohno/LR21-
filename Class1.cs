delegate string WorkerMethod(string[] x);
class Worker
{
    public string Fio(string[] M)
    {
        if(M.Length == 3 && M[0].Length>0 && M[1].Length>0 && M[2].Length>0)
        {
            return $"{M[0]} {M[1][0]}.{M[2][0]}.";
        }
        else
        {
            throw new ArgumentException();
        }
    }
    public string Fi(string[] M)
    {
        if (M.Length == 3 && M[0].Length > 0 && M[1].Length > 0)
        {
            return $"{M[0]} {M[1]}";
        }
        else
        {
            throw new ArgumentException();
        }
    }
}