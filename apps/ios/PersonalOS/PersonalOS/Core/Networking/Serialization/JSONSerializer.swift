import Foundation

struct JSONSerializer: Sendable {

    func encode<T: Encodable>(
        _ value: T
    ) throws -> Data {

        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601

        return try encoder.encode(value)
    }

    func decode<T: Decodable>(
        _ type: T.Type,
        from data: Data
    ) throws -> T {

        let decoder = JSONDecoder()

        decoder.dateDecodingStrategy = .custom { decoder in
            let container = try decoder.singleValueContainer()
            let value = try container.decode(String.self)

            let formatter = ISO8601DateFormatter()

            formatter.formatOptions = [
                .withInternetDateTime,
                .withFractionalSeconds
            ]

            if let date = formatter.date(from: value) {
                return date
            }

            formatter.formatOptions = [
                .withInternetDateTime
            ]

            if let date = formatter.date(from: value) {
                return date
            }

            throw JSONSerializationError.invalidDate(value)
        }

        return try decoder.decode(type, from: data)
    }
}