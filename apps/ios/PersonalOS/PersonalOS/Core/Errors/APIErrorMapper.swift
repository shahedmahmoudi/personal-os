import Foundation

struct APIErrorMapper: Sendable {

    let serializer: JSONSerializer

    func validate(
        _ response: HTTPResponse
    ) throws {

        guard !(200...299).contains(response.statusCode) else {
            return
        }

        let problem = try? serializer.decode(
            ProblemDetails.self,
            from: response.data
        )

        switch response.statusCode {

        case 400:
            throw APIError.badRequest(problem)

        case 401:
            throw APIError.unauthorized(problem)

        case 403:
            throw APIError.forbidden(problem)

        case 404:
            throw APIError.notFound(problem)

        case 409:
            throw APIError.conflict(problem)

        case 429:
            throw APIError.rateLimited(problem)

        case 500...599:
            throw APIError.serverError(
                response.statusCode,
                problem
            )

        default:
            throw APIError.unexpectedStatus(
                response.statusCode,
                problem
            )
        }
    }
}
