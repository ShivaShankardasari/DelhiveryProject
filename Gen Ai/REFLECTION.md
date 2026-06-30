# REFLECTION.md

# Reflection on AI Usage in DSIP

Throughout the development of the Delhivery Shipment Intelligence Platform (DSIP), AI tools such as GitHub Copilot and ChatGPT significantly improved my productivity. They helped reduce development time by suggesting boilerplate code, explaining unfamiliar concepts, and providing alternative approaches for solving problems.

The area where AI helped me the most was during the development of the ASP.NET Core Web API and the jQuery AJAX integration. One specific example was creating the CRUD API endpoints and connecting them with the frontend. AI suggested the basic controller methods, repository calls, and AJAX request structure. I modified the generated code by adding loading indicators, notifications, proper error handling, and automatic table refreshes after every operation. This allowed the frontend to communicate smoothly with the backend APIs.

AI also assisted while writing the Python End-of-Day Analytics Report. It suggested using the requests library to consume the API and helped calculate the average shipment weight and identify the heaviest shipment. It also provided guidance for exporting shipment data into a CSV file using Python's csv module.

However, AI did not always produce perfect code. One example occurred while implementing repository validations. AI suggested using generic exception handling and validating shipment status directly against the database for every request. I found this approach unnecessary for the assessment because the valid shipment statuses were fixed. Instead, I implemented validation using a predefined string array inside the repository. I identified this issue by reviewing the generated code, testing different scenarios, and comparing it with the project requirements.

Before accepting any AI-generated code, I carefully verified it by reading the logic, checking for coding best practices, testing it with multiple inputs, and ensuring it met the assessment requirements. I also debugged the application whenever the generated code produced unexpected behavior.

For future projects, I would continue using AI as a development assistant rather than relying on it completely. I would use it mainly for generating initial code, explaining complex concepts, improving documentation, and debugging issues, while always validating the output through testing and manual review. This approach helps maintain code quality while taking advantage of AI's ability to improve development speed.