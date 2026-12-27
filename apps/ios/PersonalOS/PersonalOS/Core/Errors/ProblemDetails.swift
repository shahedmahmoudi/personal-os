struct ProblemDetails: Decodable, Sendable {

    let type: String?
    let title: String?
    let status: Int?
    let detail: String?
    let instance: String?

    let errors: [String: [String]]?
    let traceId: String?
}
