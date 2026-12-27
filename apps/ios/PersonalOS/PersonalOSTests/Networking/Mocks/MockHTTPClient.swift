import Foundation
@testable import PersonalOS

struct MockHTTPClient: HTTPClient {

    let handler: @Sendable (URLRequest) async throws -> HTTPResponse

    func send(
        _ request: URLRequest
    ) async throws -> HTTPResponse {

        try await handler(request)
    }
}
