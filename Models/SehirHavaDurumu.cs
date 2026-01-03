namespace gorselodev3.Models;

public class SehirHavaDurumu
{
    public string Name { get; set; }
    public string Source => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={FormatCityName(Name)}&basla=1&bitir=5&rC=111111";

    private string FormatCityName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        // MGM usually expects uppercase English characters for the "m" parameter
        return name.ToUpper(System.Globalization.CultureInfo.CurrentCulture)
                   .Replace('Ç', 'C')
                   .Replace('Ğ', 'G')
                   .Replace('İ', 'I')
                   .Replace('Ö', 'O')
                   .Replace('Ş', 'S')
                   .Replace('Ü', 'U');
    }
}
