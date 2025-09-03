<style>
details summary {
  font-size: 2em;
  font-weight: bold;
}
</style>

# BDD (Behaviour/business driven development)

## Agenda
 1. Introduction to BDD / Reqnroll 
 2. Practical usage
 3. Examples in Connect



<details>
<summary>What?</summary>

It's a test strategy that intends to reduce the gap between technical and non-technical.
* Intends to increase the cooperation and understanding between roles
* Fits well into an agile framework
* Defines the _behaviour_ of the system, not the technical

</details>

<details>
<summary>Why?</summary>

* Let others define the tests for you (sometimes..)
* Have a common language that "all" can understand
* Test larger behaviours of the code, not small units
* Living documentation - it's readable and updated to match the code

**How does BDD help different roles?**
- **Developers:** Write tests that describe system behavior, not just implementation—making refactoring safer and requirements clearer.
- **PO/PM:** Directly influence acceptance criteria; scenarios become part of the specification.
- **Testers:** Collaborate early, automate acceptance criteria, and ensure coverage of business requirements.
</details>


<details>
<summary>How?</summary>


* Cucumber:
    * A framework created for BDD
    * https://cucumber.io/
    * https://cucumber.io/docs/cucumber/
    * Uses a language called Gherkin
* Reqnroll / Specflow
    * Framework for .NET to write tests
    * `dotnet new install Reqnroll.Templates.DotNet`
</details>


