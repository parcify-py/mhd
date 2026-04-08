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
        }).ToList();

        zastavka.DataSource = data;
    }
    
    private async void zastavka_SelectedIndexChanged_1(object sender, EventArgs e)
    {
        if (zastavka.SelectedValue != null && figo.SelectedItem != null)
        {
            Console.WriteLine("test");
            string selectId = zastavka.SelectedValue.ToString();
            string line_1 = figo.SelectedItem.ToString();
            Console.WriteLine(line_1);
            Console.WriteLine(selectId);
            
            HttpClient client = new HttpClient();
        
            string json_line = await client.GetStringAsync("https://mhd.adamhojer.cz/departures?line="+line_1+"&stop="+selectId);
            JsonNode depart = JsonNode.Parse(json_line);
            var data_dep = depart.AsArray().Select(u => new
            {
                linka = u["linka"].ToString(),
                smer = u["smer"].ToString(),
                departure = DateTime.Parse(u["cas_odjezdu"].ToString()).ToShortTimeString()
            }).ToList();

            datagrid.DataSource = data_dep;
        }
        
        
        
    }


    private void datagrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
    }


    
}




