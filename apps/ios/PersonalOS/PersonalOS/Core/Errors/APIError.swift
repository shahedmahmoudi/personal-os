import Foundation

enum APIError: Error, Sendable {

    case requestFailed
    case transport(URLError.Code)
    case invalidResponse

    case badRequest(ProblemDetails?)
    case unauthorized(ProblemDetails?)
    case forbidden(ProblemDetails?)
    case notFound(ProblemDetails?)
    case conflict(ProblemDetails?)
    case rateLimited(ProblemDetails?)

    case serverError(Int, ProblemDetails?)
    case unexpectedStatus(Int, ProblemDetails?)

    case decodingFailed
}
