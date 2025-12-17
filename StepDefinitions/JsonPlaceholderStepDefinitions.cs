using RestSharp;
using FluentAssertions;
using TechTalk.SpecFlow;
using System.Net;
using Newtonsoft.Json.Linq;
using System;

namespace ApiTestingLab.StepDefinitions
{
    [Binding]
    public class JsonPlaceholderStepDefinitions 
    {
        private RestClient _client;
        private RestRequest _request = default!;
        private RestResponse _response = default!;

        public JsonPlaceholderStepDefinitions()
        {
            _client = new RestClient("https://jsonplaceholder.typicode.com");
        }

        [When(@"I request the post with ID 1 from JSONPlaceholder")]
        public void WhenIRequestThePostWithID1FromJSONPlaceholder()
        {
            _request = new RestRequest("/posts/1", Method.Get);
            _response = _client.Execute(_request);
        }

        [Then(@"the post response should be successful")]
        public void ThenThePostResponseShouldBeSuccessful()
        {
            _response.IsSuccessful.Should().BeTrue(because: $"API request failed. " +
                $"Status: {_response.StatusCode}. Error: {_response.ErrorMessage}");
        }

        [Then(@"the response should contain the correct post data")]
        public void ThenTheResponseShouldContainTheCorrectPostData()
        {
            _response.Content.Should().NotBeNullOrEmpty();
            
            var content = JObject.Parse(_response.Content!);

            Console.WriteLine("--- Received JSON object: ---");
            Console.WriteLine(content.ToString(Newtonsoft.Json.Formatting.Indented));
            Console.WriteLine("---------------------------");

            content["userId"]!.Value<int>().Should().Be(1);
            content["id"]!.Value<int>().Should().Be(1);
            content["title"]!.ToString().Should().NotBeNullOrEmpty();
            content["body"]!.ToString().Should().NotBeNullOrEmpty();
        }
    }
}