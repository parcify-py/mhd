using System.Text.Json.Nodes;

namespace MHDollololo;
using Newtonsoft.Json;
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load_1(object sender, EventArgs e)
    {
        HttpClient client = new HttpClient();
        string json = await client.GetStringAsync("https://mhd.adamhojer.cz/lines");

        JsonNode lines = JsonNode.Parse(json);

        foreach (var line in lines.AsArray())
        {
            figo.Items.Add(line);
        } 
        
        string jsonn = await client.GetStringAsync("https://mhd.adamhojer.cz/stops");
        
        JsonNode stops = JsonNode.Parse(jsonn);
        
        var data = stops.AsArray().Select(u => new
        {
            id = u["unique_id"].ToString(),
            Nazev = u["stop_name"].ToString()
        }).ToString();

        zastavka.DataSource = data;
    }

    
}




