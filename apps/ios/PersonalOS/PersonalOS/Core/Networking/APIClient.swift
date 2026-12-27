import Foundation

struct APIClient: Sendable {

    let httpClient: any HTTPClient
    let requestBuilder: APIRequestBuilder
    let serializer: JSONSerializer
    let errorMapper: APIErrorMapper

    func send<T: Decodable & Sendable>(
        _ endpoint: APIEndpoint,
        as type: T.Type
    ) async throws -> T {

        let response = try await execute(endpoint)

        try Task.checkCancellation()

        let result: T

        do {
            result = try serializer.decode(
                type,
                from: response.data
            )
        } catch {
            try Task.checkCancellation()
            throw APIError.decodingFailed
        }

        try Task.checkCancellation()

        return result
    }

    func send(
        _ endpoint: APIEndpoint
    ) async throws {

        _ = try await execute(endpoint)

        try Task.checkCancellation()
    }

    private func execute(
        _ endpoint: APIEndpoint
    ) async throws -> HTTPResponse {

        try Task.checkCancellation()

        let request: URLRequest

        do {
            request = try requestBuilder.build(endpoint)
        } catch {
            throw APIError.requestFailed
        }

        try Task.checkCancellation()

        let response: HTTPResponse

        do {
            response = try await httpClient.send(request)
        } catch is CancellationError {
            throw CancellationError()
        } catch let error as URLError {

            try Task.checkCancellation()

            if error.code == .cancelled {
                throw CancellationError()
            }

            throw APIError.transport(error.code)

        } catch HTTPClientError.invalidResponse {
            try Task.checkCancellation()
            throw APIError.invalidResponse
        } catch {
            try Task.checkCancellation()
            throw APIError.requestFailed
        }

        try Task.checkCancellation()

        try errorMapper.validate(response)

        return response
    }
}
