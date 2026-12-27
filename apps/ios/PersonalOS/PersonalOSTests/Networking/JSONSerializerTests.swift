import Foundation
import Testing
@testable import PersonalOS

@MainActor
struct JSONSerializerTests {

    private struct TestModel: Codable, Equatable, Sendable {
        let title: String
        let priority: String
    }

    private struct DateModel: Decodable, Sendable {
        let createdAt: Date
    }

    private let serializer = JSONSerializer()

    @Test
    func shouldEncodeAndDecodeModel() throws {

        let model = TestModel(
            title: "Learn Swift",
            priority: "normal"
        )

        let data = try serializer.encode(model)

        let result = try serializer.decode(
            TestModel.self,
            from: data
        )

        #expect(result == model)
    }

    @Test(arguments: [
        "2026-12-27T18:30:00Z",
        "2026-12-27T18:30:00.1234567+00:00"
    ])
    func shouldDecodeISO8601Date(
        value: String
    ) throws {

        let json = """
        {"createdAt":"\(value)"}
        """

        let result = try serializer.decode(
            DateModel.self,
            from: Data(json.utf8)
        )

        let expected = Date(
            timeIntervalSince1970: 1798396200
        )

        #expect(
            abs(result.createdAt.timeIntervalSince(expected)) < 1
        )
    }

    @Test
    func shouldRejectInvalidJSON() {

        #expect(throws: DecodingError.self) {
            try serializer.decode(
                TestModel.self,
                from: Data("invalid-json".utf8)
            )
        }
    }

    @Test
    func shouldRejectInvalidDate() {

        let json = """
        {"createdAt":"invalid-date"}
        """

        #expect(throws: JSONSerializationError.self) {
            try serializer.decode(
                DateModel.self,
                from: Data(json.utf8)
            )
        }
    }
}
