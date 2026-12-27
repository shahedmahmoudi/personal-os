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

        do {
            return try serializer.decode(
                type,
                from: response.data
            )
        } catch {
            throw APIError.decodingFailed
        }
    }

    func send(
        _ endpoint: APIEndpoint
    ) async throws {

        _ = try await execute(endpoint)
    }

    private func execute(
        _ endpoint: APIEndpoint
    ) async throws -> HTTPResponse {

        let request: URLRequest

        do {
            request = try requestBuilder.build(endpoint)
        } catch {
            throw APIError.requestFailed
        }

        let response: HTTPResponse

        do {
            response = try await httpClient.send(request)
        } catch is CancellationError {
            throw CancellationError()
        } catch let error as URLError {
            if error.code == .cancelled {
                throw CancellationError()
            }

            throw APIError.transport(error.code)
        } catch HTTPClientError.invalidResponse {
            throw APIError.invalidResponse
        } catch {
            throw APIError.requestFailed
        }

        try errorMapper.validate(response)

        return response
    }
}
