import Foundation
import Testing
@testable import PersonalOS

@MainActor
struct APIErrorMapperTests {

    private let mapper = APIErrorMapper(
        serializer: JSONSerializer()
    )

    @Test(arguments: [200, 201, 204, 299])
    func shouldAcceptSuccessfulResponse(
        statusCode: Int
    ) throws {

        try mapper.validate(
            HTTPResponse(
                data: Data(),
                statusCode: statusCode
            )
        )
    }

    @Test
    func shouldMapConflictWithProblemDetails() {

        let json = """
        {
            "title": "Invalid task state",
            "status": 409
        }
        """

        let response = HTTPResponse(
            data: Data(json.utf8),
            statusCode: 409
        )

        #expect {
            try mapper.validate(response)
        } throws: { error in
            guard case APIError.conflict(let problem) = error else {
                return false
            }

            return problem?.status == 409 &&
                problem?.title == "Invalid task state"
        }
    }

    @Test
    func shouldMapServerErrorWithoutJSON() {

        let response = HTTPResponse(
            data: Data("Internal Server Error".utf8),
            statusCode: 500
        )

        #expect {
            try mapper.validate(response)
        } throws: { error in

            guard case APIError.serverError(
                let status,
                let problem
            ) = error else {
                return false
            }

            return status == 500 && problem == nil
        }
    }
}
