


# APITestProject1: DummyJSON API Test Automation

An API test automation framework written in C# using Playwright (APIRequestContext), 
NUnit and Reqnroll (BDD). It validates the Auth, Users, Products and Carts. 
endpoints of https://dummyjson.com/ through nine readable, business-style scenarios.

1.	Auth
a.	Create a test that authenticates the user and stores the access token 
b.	Validate the Id, first name and last name of the current authenticated user

2.	Users
a.	Verify and validate how many users have red hair
b.	Add a new user. Your request should contain the following details;
i.	FirstName
ii.	LastName
iii Age
iv.	Gender
v.	Hair Colour & Type
vi.	Full Address (including all relevant sub elements of the address obj

3.	Products
a.	Verify and validate the price of iPhone 13 Pro
b.	Using the pagination request function, retrieve the 15th Product from the list of products. Verify and validate Id, Title, and Price of the product. Your response object should ONLY contain this product.
c.	Update the Title of product Id 121 validate the updated product title in your response.

4.	Cart 
a.	Add 5 products to a cart and using the response validate the total ‘discounted percentage’ total. Please note this value is different to the discount total value, which refers to the price as opposed to the total discount percentage value.
b.	Delete a Card(Cart)

 # Tech Stack: Tools
- C#.NET
- Playwright for .NET APIRequestContext: Sends the HTTP calls. No browser is launched for API tests 
- NUnit: Test runner and assertions
- Reqnroll: Lets the scenarios be written in plain English (Gherkin) and bound to C# steps definitions

# How to run it
Prerequisites: the .NET SDK (8.0 or later) and, optionally, Visual Studio 2022 or 2026.

- In Visual Studio: open the .csproj, build, then use Test Explorer → Run All or Run each feature.
- No browser install needed.API testing doesn't need playwright install.
- Test credentials: (username: emilys/password: emilyspass) are DummyJSON's public demo account. No real secrets are stored in this repo.

## Project structure
APITestProject1/
- Features/          Gherkin scenarios (Authentication, Users, Products, Carts)
- StepDefinitions/   C# behind each steps + common, one class per resource.
- Clients/           One class per resource, plus ApiClient, ApiClients and ApiResponse
- Models/            Plain C# classes that mirror the JSON
- Support/           Hooks, ScenarioState, Json settings, Config, README.
- reqnroll.json      Reqnroll settings


# Folder: Job in one line 
- Features:  What we test, written in Gherkin English language for effective collaboration between
  technical and non- technical stakeholders.
- StepDefinitions: are defined steps derived from Feature files, each step runs and asserts.
- Clients: Where each endpoint lives, so tests never contain URLs.
- Models: The shape of the data we send and receive.
- Support: Setup, clean-up and settings shared by every class, and README that explain in high level the project.

# How a test flows

- Feature sentence
      
- Step definition => asserts, never builds requests.
     
- Resource client => UsersApi, ProductsApi, AuthenticationApi,CartsApi. knows the endpoint)
      
- ApiClient  => the single class that talks to Playwright
      
# DummyJSON API
      
- ApiResponse => status + body copy =>  Read<Model>() => assertions

For example, ""When I add the new user"" calls ""Api.Users.AddAsync(user)"". 
That builds POST "users/add," "ApiClient" turns the object into JSON and sends it, 
and the step then asserts on the "ApiResponse" that comes back.


# Use of AI (disclosure)
- I believe in being open about this, so here is exactly how AI was involved.
- I used an AI assistant (Anthropic's Claude) while building this project.

# Where AI helped: 
- Client classes and models; explaining concepts such as BDD bindings,
- async/await and JSON handling; suggesting fixes when I hit build and binding errors
# What I did myself:
- Created the solution in Visual Studio, installed the packages, built the folder structure, 
- With my UI automation framework setup from scratch experience, using similar test stack- tools, I Drafted the initial framework structure and first versions of the feature files,
brought the code into the project, fixed the compile, namespace, configuration and step-binding issues that came up
for example duplicate step definitions and reqnroll.json setup)
- Ran the suite, and confirmed all nine scenarios pass against the live API 
# Responsible-use notes
- AI-generated code was reviewed, built and executed by me before being committed to avoid hallucination. 
I did not paste anything in blindly.
- No secrets or private data were shared with the AI. The only credentials in this repo are DummyJSON's public demo account.
- I take responsibility for the final code, including any mistakes in it.

