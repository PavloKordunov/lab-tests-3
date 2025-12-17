using RestSharp;
using FluentAssertions;
using TechTalk.SpecFlow;
using System.Net;
using Newtonsoft.Json.Linq;
using System;

namespace ApiTestingLab.StepDefinitions
{
    [Binding]
    public class BookingStepDefinitions
    {
        private RestClient _client;
        private RestRequest _request = default!;
        private RestResponse _response = default!;
        private JObject _bookingPayload = default!;
        private int _bookingId;

        public BookingStepDefinitions()
        {
            _client = new RestClient("https://restful-booker.herokuapp.com");
        }

        [Given(@"I have a new booking payload")]
        public void GivenIHaveANewBookingPayload()
        {
            _bookingPayload = new JObject
            {
                ["firstname"] = "Jim",
                ["lastname"] = "Brown",
                ["totalprice"] = 111,
                ["depositpaid"] = true,
                ["bookingdates"] = new JObject
                {
                    ["checkin"] = "2026-01-01",
                    ["checkout"] = "2026-01-10"
                },
                ["additionalneeds"] = "Breakfast"
            };
        }

        [When(@"I create a new booking")]
        public void WhenICreateANewBooking()
        {
            _request = new RestRequest("/booking", Method.Post);
            _request.AddHeader("Content-Type", "application/json");
            _request.AddHeader("Accept", "application/json");
            _request.AddJsonBody(_bookingPayload.ToString());
            _response = _client.Execute(_request);
        }

        [Then(@"the booking should be created successfully")]
        public void ThenTheBookingShouldBeCreatedSuccessfully()
        {
            _response.StatusCode.Should().Be(HttpStatusCode.OK);
            _response.Content.Should().NotBeNullOrEmpty();
            var responseBody = JObject.Parse(_response.Content!);
            responseBody.Should().NotBeNull();
            _bookingId = responseBody["bookingid"]!.Value<int>();
            _bookingId.Should().BeGreaterThan(0);
        }

        [Then(@"I can retrieve the booking by ID")]
        public void ThenICanRetrieveTheBookingByID()
        {
            _request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            _request.AddHeader("Accept", "application/json");
            _response = _client.Execute(_request);
            _response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var responseBody = JObject.Parse(_response.Content!);
            responseBody["firstname"]!.ToString().Should().Be("Jim");
        }

        [When(@"I update the booking details")]
        public void WhenIUpdateTheBookingDetails()
        {
            var authRequest = new RestRequest("/auth", Method.Post);
            authRequest.AddJsonBody(new { username = "admin", password = "password123" });
            var authResponse = _client.Execute(authRequest);
            var token = JObject.Parse(authResponse.Content!)["token"]!.ToString();

            _request = new RestRequest($"/booking/{_bookingId}", Method.Put);
            _request.AddHeader("Content-Type", "application/json");
            _request.AddHeader("Accept", "application/json");
            _request.AddHeader("Cookie", $"token={token}");

            _bookingPayload["firstname"] = "James";
            _request.AddJsonBody(_bookingPayload.ToString());
            _response = _client.Execute(_request);
        }

        [Then(@"the booking should be updated successfully")]
        public void ThenTheBookingShouldBeUpdatedSuccessfully()
        {
            _response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseBody = JObject.Parse(_response.Content!);
            responseBody["firstname"]!.ToString().Should().Be("James");
        }

        [When(@"I delete the booking")]
        public void WhenIDeleteTheBooking()
        {
            var authRequest = new RestRequest("/auth", Method.Post);
            authRequest.AddJsonBody(new { username = "admin", password = "password123" });
            var authResponse = _client.Execute(authRequest);
            var token = JObject.Parse(authResponse.Content!)["token"]!.ToString();

            _request = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            _request.AddHeader("Content-Type", "application/json");
            _request.AddHeader("Cookie", $"token={token}");
            _response = _client.Execute(_request);
        }

        [Then(@"the booking should be successfully deleted")]
        public void ThenTheBookingShouldBeSuccessfullyDeleted()
        {
            _response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }
}