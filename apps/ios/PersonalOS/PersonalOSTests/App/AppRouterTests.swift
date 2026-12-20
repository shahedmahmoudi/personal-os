import Testing
@testable import PersonalOS

@MainActor
struct AppRouterTests {

    @Test
    func initialPathShouldBeEmpty() {
        let router = AppRouter()

        #expect(router.path.isEmpty)
    }

    @Test
    func navigateShouldAppendRoute() {
        let router = AppRouter()

        router.navigate(to: .planner)

        #expect(router.path == [.planner])
    }

    @Test
    func goBackShouldRemoveLastRoute() {
        let router = AppRouter()

        router.navigate(to: .planner)
        router.navigate(to: .settings)
        router.goBack()

        #expect(router.path == [.planner])
    }

    @Test
    func goBackShouldHandleEmptyPath() {
        let router = AppRouter()

        router.goBack()

        #expect(router.path.isEmpty)
    }

    @Test
    func goToRootShouldClearPath() {
        let router = AppRouter()

        router.navigate(to: .planner)
        router.navigate(to: .settings)
        router.goToRoot()

        #expect(router.path.isEmpty)
    }
}