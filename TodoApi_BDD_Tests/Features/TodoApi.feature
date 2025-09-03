Feature: Todo Api

    Scenario: Get all open items
        Given the following todo items exists in the database
          | Id | Title | Text  | CreatedAt  | UpdatedAt | Completed | CompletedAt |
          | 1  | Test1 | Test1 | 2025-09-03 |           | false     |             |
          | 2  | Test2 | Test2 | 2025-09-03 |           | true      |             |
        When I call GET endpoint /todo/open
        Then the returned response status code is 200
        And the returned response is
        """
        [
            {
            "id": 1,
            "title": "Test1",
            "text": "Test1",
            "createdAt": "2025-09-03",
            "updatedAt": null,
            "completed": false,
            "completedAt": null
            }
        ]
        """

    Scenario: Add a new todo item        
        When I call POST endpoint /todo/add with payload
        """
        {
            "title": "Title1",
            "text": "Text1"
        }
        """
        Then the returned response status code is 200
        And the following todo item exists in database
          | Id | Title  | Text  | CreatedAt  | Completed |
          | 1  | Title1 | Text1 | 2025-09-03 | false     |

    Scenario: Update existing todo item
        Given the following todo items exists in the database
          | Id | Title | Text  | CreatedAt  | UpdatedAt | Completed | CompletedAt |
          | 1  | Test1 | Test1 | 2025-09-03 |           | false     |             |
        When I call PUT endpoint /todo/update/1 with payload
        """
        {
            "title": "889c79e5-109e-48bd-a104-90a414bdddfa",
            "text": "Text1"
        }
        """
        Then the returned response status code is 200
        And the following todo item exists in database
          | Id | Title                                | Text  | CreatedAt  | Completed |
          | 1  | 889c79e5-109e-48bd-a104-90a414bdddfa | Text1 | 2025-09-03 | false     |