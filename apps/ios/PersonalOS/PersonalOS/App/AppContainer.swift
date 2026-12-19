import Foundation

@MainActor
final class AppContainer {

    let configuration: AppConfiguration

    init(configuration: AppConfiguration) {
        self.configuration = configuration
    }
}