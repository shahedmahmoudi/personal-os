import Foundation
import Testing
@testable import PersonalOS

@MainActor
struct APIRequestBuilderTests {

    private func makeBuilder() throws -> APIRequestBuilder {
        APIRequestBuilder(
            baseURL: try #require(
                URL(string: "https://example.com")
            )
        )
    }

    @Test
    func shouldBuildGetRequest() throws {

        let builder = try makeBuilder()

        let request = try builder.build(
            APIEndpoint(path: "api/v1/planner/tasks")
        )

        #expect(request.httpMethod == "GET")

        #expect(
            request.url?.absoluteString ==
            "https://example.com/api/v1/planner/tasks"
        )

        #expect(
            request.value(forHTTPHeaderField: "Accept")
            == "application/json"
        )
    }

    @Test
    func shouldEncodeQueryParameters() throws {

        let builder = try makeBuilder()

        let request = try builder.build(
            APIEndpoint(
                path: "tasks",
                queryItems: [
                    URLQueryItem(
                        name: "search",
                        value: "Learn Swift & C#"
                    )
                ]
            )
        )

        let url = try #require(request.url)

        let components = URLComponents(
            url: url,
            resolvingAgainstBaseURL: false
        )

        #expect(
            components?.queryItems?.first?.value ==
            "Learn Swift & C#"
        )
    }

    @Test
    func shouldBuildPostRequestWithBody() throws {

        let builder = try makeBuilder()
        let body = Data("{}".utf8)

        let request = try builder.build(
            APIEndpoint(
                path: "tasks",
                method: .post,
                body: body
            )
        )

        #expect(request.httpMethod == "POST")
        #expect(request.httpBody == body)

        #expect(
            request.value(forHTTPHeaderField: "Content-Type")
            == "application/json"
        )
    }

    @Test
    func shouldApplyCustomHeaders() throws {

        let builder = try makeBuilder()

        let request = try builder.build(
            APIEndpoint(
                path: "tasks",
                headers: ["X-Test": "test-value"]
            )
        )

        #expect(
            request.value(forHTTPHeaderField: "X-Test")
            == "test-value"
        )
    }

    @Test(arguments: [
        "",
        "/",
        "../tasks",
        "https://example.com",
        "tasks?page=1",
        "tasks#fragment"
    ])
    func shouldRejectInvalidPath(
        path: String
    ) throws {

        let builder = try makeBuilder()

        #expect(throws: APIRequestError.self) {
            try builder.build(
                APIEndpoint(path: path)
            )
        }
    }
}
