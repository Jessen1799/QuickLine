using System;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace QuickLine.DisplayScreen.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly HttpClient _client;
    //Property in which we will use to bind to view in order to showcase current queue number.
    [ObservableProperty] public partial int CurrentQueueNumber { get; set; } = 0;
    
    public MainViewModel()
    {
        //Instantiating 'HttpClient' with backend adress
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5082/")
        };
    }

    /// <summary>
    /// Method continously sends GET requests to API
    /// When queue number changes, property is set and notifies all and UI is updated with new number.
    /// </summary>
    [RelayCommand]
    public async Task RequestCurrentNumberEndpoint()
    {
        //Call an async GET to the endpoint and store HttpResponse in variable
        //Convert the HttpResponseMessage to int
        //check that int is not equal to value in property
        //Store the int in the observableproperty
        //Set property with new value if not equal
        //Tænk loop ind eller hvordan skal flowet lige være der...
        //while(true) loop, den vil altid være sand og == loop kører altid
        while (true)
        {
            //GET request to specified endpoint (API), store response
            var httpResponse = await _client.GetAsync("currentnumber");

            //Converts HttpResponseMessage -> int
            var response = int.Parse(httpResponse.Content.ReadAsStringAsync().Result);
        
            //Check if change occured serverside
            if (response != CurrentQueueNumber)
            {
                //Set property if change occured
                CurrentQueueNumber = response;
            }
            
            //Delay to not spam API with requests
            await Task.Delay(5000);
        }
        /*
        var httpResponse = await _client.GetAsync("currentnumber");

        var response = int.Parse(httpResponse.Content.ReadAsStringAsync().Result);
        
        if (response == CurrentQueueNumber)
        {
            return;
        }
        
        CurrentQueueNumber = response;*/
    }
    
    
    
}