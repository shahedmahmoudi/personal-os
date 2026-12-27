import Foundation

struct APIRequestBuilder: Sendable {

    let baseURL: URL

    func build(
        _ endpoint: APIEndpoint
    ) throws -> URLRequest {

        let segments = endpoint.path.split(separator: "/")

        guard
            !segments.isEmpty,
            !segments.contains(where: {
                $0 == "." || $0 == ".."
            }),
            !endpoint.path.contains("://"),
            !endpoint.path.contains("?"),
            !endpoint.path.contains("#")
        else {
            throw APIRequestError.invalidPath
        }

        let url = segments.reduce(baseURL) {
            $0.appendingPathComponent(String($1))
        }

        guard var components = URLComponents(
            url: url,
            resolvingAgainstBaseURL: false
        ) else {
            throw APIRequestError.invalidURL
        }

        components.queryItems = endpoint.queryItems.isEmpty
            ? nil
            : endpoint.queryItems

        guard let requestURL = components.url else {
            throw APIRequestError.invalidURL
        }

        var request = URLRequest(url: requestURL)

        request.httpMethod = endpoint.method.rawValue
        request.httpBody = endpoint.body

        request.setValue(
            "application/json",
            forHTTPHeaderField: "Accept"
        )

        if endpoint.body != nil {
            request.setValue(
                "application/json",
                forHTTPHeaderField: "Content-Type"
            )
        }

        for (key, value) in endpoint.headers {
            request.setValue(
                value,
                forHTTPHeaderField: key
            )
        }

        return request
    }
}
