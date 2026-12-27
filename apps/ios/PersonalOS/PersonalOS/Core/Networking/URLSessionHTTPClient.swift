import Foundation

final class URLSessionHTTPClient: HTTPClient {

    private let session: URLSession

    init(session: URLSession = .shared) {
        self.session = session
    }

    func send(
        _ request: URLRequest
    ) async throws -> HTTPResponse {

        try Task.checkCancellation()

        let (data, response) = try await session.data(
            for: request
        )

        try Task.checkCancellation()

        guard let httpResponse = response as? HTTPURLResponse else {
            throw HTTPClientError.invalidResponse
        }

        return HTTPResponse(
            data: data,
            statusCode: httpResponse.statusCode
        )
    }
}
