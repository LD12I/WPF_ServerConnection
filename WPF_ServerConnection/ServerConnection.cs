using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WPF_ServerConnection;


    public class ServerConnection
    {
    HttpClient client = new HttpClient();
    string baseURL = "";

    public ServerConnection(string url)
    { 

        if (url.StartsWith("http://"))
        {
            baseURL = url;
        }
        else
        {
            throw new ArgumentException("URL ERROR...");
        }

    }



    public async Task<List<Owners>> GetOwners()
    {


        List<Owners> res = new List<Owners>();
        string url = baseURL + "/owners";
        try
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            res = JsonSerializer.Deserialize<List<Owners>>(await response.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            MessageBox.Show(err.Message);
        }
        return res;
            
    }

    public async Task<List<Manufacturers>> GetManufacturers()
    {
        List<Manufacturers> res = new List<Manufacturers>();
        string url = baseURL + "/manufacturers";
        try
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            res = JsonSerializer.Deserialize<List<Manufacturers>>(await response.Content.ReadAsStringAsync());

        }
        catch (Exception err)
        {
            MessageBox.Show(err.Message);
        }

        return res;
    }

    public async Task<List<Cars>> GetCars()
    {
        List<Cars> res = new List<Cars>();
        string url = baseURL + "/cars";
        try
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            res = JsonSerializer.Deserialize<List<Cars>>(await response.Content.ReadAsStringAsync());

        }
        catch (Exception err)
        {
            MessageBox.Show(err.Message);
        }

        return res;
    }


    public async Task<Message> PostOwners(string name, string year, string location, string CarID)
    {
        Message ms = new Message();

        string url = baseURL + "/owners";
        try
        {
            var jsonData = new
            {
                name = name,
                year= year,
                location = location,
                CarID = CarID
            };

            string jsonString = JsonSerializer.Serialize(jsonData);
            HttpContent content = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");

            HttpResponseMessage res = await client.PostAsync(url, content);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {

            MessageBox.Show(err.Message);
        }


        return ms;
    }



    public async Task<Message> PostCars(int markID, string model, int hp, string year, int wheelS)
    {
        Message ms = new Message();

        string url = baseURL + "/cars";
        try
        {
            var jsonData = new
            {
                markID = markID,
                model = model,
                hp = hp,
                year = year,
                wheelS = wheelS
            };

            string jsonString = JsonSerializer.Serialize(jsonData);
            HttpContent content = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");

            HttpResponseMessage res = await client.PostAsync(url, content);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            MessageBox.Show(err.Message);
        }


        return ms;
    }



    public async Task<Message> PostManufact(string name, string yearF, string country, string yearM)
    {
        Message ms = new Message();

        string url = baseURL + "/manufacturers";
        try
        {
            var jsonData = new
            {
                name = name,
                yearF = yearF,
                country = country,
                yearM = yearM,
            };

            string jsonString = JsonSerializer.Serialize(jsonData);
            HttpContent content = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");

            HttpResponseMessage res = await client.PostAsync(url, content);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            MessageBox.Show(err.Message);
        }


        return ms;
    }






    public async Task<Message> DeleteCar(int id)
    {
        Message ms = new Message();

        string url = baseURL + "/cars/" + id;
        try
        {
            HttpResponseMessage res = await client.DeleteAsync(url);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            Console.WriteLine(err.Message);
        }


        return ms;
    }



    public async Task<Message> DeleteOwner(int id)
    {
        Message ms = new Message();

        string url = baseURL + "/owners/" + id;
        try
        {
            HttpResponseMessage res = await client.DeleteAsync(url);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            Console.WriteLine(err.Message);
        }


        return ms;
    }


    public async Task<Message> DeleteManuf(int id)
    {
        Message ms = new Message();

        string url = baseURL + "/manufacturers/" + id;
        try
        {
            HttpResponseMessage res = await client.DeleteAsync(url);
            res.EnsureSuccessStatusCode();
            ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
        }
        catch (Exception err)
        {
            Console.WriteLine(err.Message);
        }


        return ms;
    }
}
