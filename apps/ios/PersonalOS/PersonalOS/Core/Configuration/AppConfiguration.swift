import Foundation

enum ConfigurationError: Error {
    case invalidAPIBaseURL
}

struct AppConfiguration: Sendable {

    let apiBaseURL: URL

    static func load(
        from bundle: Bundle = .main
    ) throws -> AppConfiguration {

        guard
            let value = bundle.object(
                forInfoDictionaryKey: "API_BASE_URL"
            ) as? String,
            let url = URL(string: value),
            let scheme = url.scheme,
            ["http", "https"].contains(scheme),
            let host = url.host,
            !host.isEmpty
        else {
            throw ConfigurationError.invalidAPIBaseURL
        }

        return AppConfiguration(apiBaseURL: url)
    }
}
