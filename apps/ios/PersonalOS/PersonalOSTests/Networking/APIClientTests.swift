import Foundation
import Testing
@testable import PersonalOS

@MainActor
struct APIClientTests {

    private struct TestModel: Decodable, Sendable {
        let title: String
    }

    private func makeClient(
        httpClient: any HTTPClient
    ) throws -> APIClient {

        let serializer = JSONSerializer()

        return APIClient(
            httpClient: httpClient,
            requestBuilder: APIRequestBuilder(
                baseURL: try #require(
                    URL(string: "https://example.com")
                )
            ),
            serializer: serializer,
            errorMapper: APIErrorMapper(
                serializer: serializer
            )
        )
    }

    @Test
    func shouldDecodeSuccessfulResponse() async throws {

        let mock = MockHTTPClient { _ in
            HTTPResponse(
                data: Data("""
                {"title":"Learn Swift"}
                """.utf8),
                statusCode: 200
            )
        }

        let client = try makeClient(httpClient: mock)

        let result = try await client.send(
            APIEndpoint(path: "tasks"),
            as: TestModel.self
        )

        #expect(result.title == "Learn Swift")
    }

    @Test
    func shouldHandleNoContentResponse() async throws {

        let mock = MockHTTPClient { _ in
            HTTPResponse(
                data: Data(),
                statusCode: 204
            )
        }

        let client = try makeClient(httpClient: mock)

        try await client.send(
            APIEndpoint(
                path: "tasks/complete",
                method: .post
            )
        )
    }

    @Test
    func shouldMapDecodingFailure() async throws {

        let mock = MockHTTPClient { _ in
            HTTPResponse(
                data: Data("invalid-json".utf8),
                statusCode: 200
            )
        }

        let client = try makeClient(httpClient: mock)

        await #expect {
            try await client.send(
                APIEndpoint(path: "tasks"),
                as: TestModel.self
            )
        } throws: { error in
            guard case APIError.decodingFailed = error else {
                return false
            }

            return true
        }
    }

    @Test
    func shouldMapTransportError() async throws {

        let mock = MockHTTPClient { _ in
            throw URLError(.notConnectedToInternet)
        }

        let client = try makeClient(httpClient: mock)

        await #expect {
            try await client.send(
                APIEndpoint(path: "tasks")
            )
        } throws: { error in

            guard case APIError.transport(let code) = error else {
                return false
            }

            return code == .notConnectedToInternet
        }
    }

    @Test
    func shouldPreserveCancellation() async throws {

        let mock = MockHTTPClient { _ in
            throw CancellationError()
        }

        let client = try makeClient(httpClient: mock)

        await #expect(throws: CancellationError.self) {
            try await client.send(
                APIEndpoint(path: "tasks")
            )
        }
    }

    @Test
    func shouldCancelRequest() async throws {

        let mock = MockHTTPClient { _ in

            try await Task.sleep(for: .seconds(30))

            return HTTPResponse(
                data: Data(),
                statusCode: 204
            )
        }

        let client = try makeClient(httpClient: mock)

        let task = Task {
            try await client.send(
                APIEndpoint(path: "tasks")
            )
        }

        task.cancel()

        await #expect(throws: CancellationError.self) {
            try await task.value
        }
    }
}
