using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Application.Security;
using CtaSupervision.Domain.Common;
using CtaSupervision.Infrastructure.Security;

namespace CtaSupervision.Tests.Application;

[TestFixture]
public sealed class UserServiceTests
{
    private const string ValidPassword = "MotDePasse-1";

    private InMemoryUserAccountRepository _repository = null!;
    private UserService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryUserAccountRepository();
        _service = new UserService(_repository, new AspNetPasswordHasher());
    }

    private Task<OperationResult> CreateAsync(string userName, string role = Roles.Viewer) =>
        _service.CreateAsync(new NewUser(userName, userName, role, ValidPassword), CancellationToken.None);

    [Test]
    public async Task Un_compte_cree_peut_se_connecter_sans_que_le_mot_de_passe_soit_stocke_en_clair()
    {
        await CreateAsync("Alice");

        var account = await _service.AuthenticateAsync("alice", ValidPassword, CancellationToken.None);

        Assert.That(account, Is.Not.Null);
        Assert.That(account!.PasswordHash, Does.Not.Contain(ValidPassword));
    }

    [Test]
    public async Task Un_mauvais_mot_de_passe_est_refuse()
    {
        await CreateAsync("alice");

        Assert.That(await _service.AuthenticateAsync("alice", "mauvais-mdp", CancellationToken.None), Is.Null);
    }

    [Test]
    public async Task Un_identifiant_inconnu_est_refuse()
    {
        Assert.That(await _service.AuthenticateAsync("inconnu", ValidPassword, CancellationToken.None), Is.Null);
    }

    [Test]
    public async Task Un_identifiant_deja_utilise_est_refuse_quelle_que_soit_la_casse()
    {
        await CreateAsync("alice");

        var result = await _service.CreateAsync(new NewUser("ALICE", "Alice", Roles.Viewer, ValidPassword), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
    }

    [TestCase("", "Alice", Roles.Viewer, ValidPassword)]
    [TestCase("alice", "", Roles.Viewer, ValidPassword)]
    [TestCase("alice", "Alice", "SuperUser", ValidPassword)]
    [TestCase("alice", "Alice", Roles.Viewer, "court")]
    public async Task Une_saisie_invalide_est_refusee(string userName, string displayName, string role, string password)
    {
        var result = await _service.CreateAsync(new NewUser(userName, displayName, role, password), CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(await _repository.GetAllAsync(CancellationToken.None), Is.Empty);
    }

    [Test]
    public async Task On_ne_peut_pas_supprimer_son_propre_compte()
    {
        await CreateAsync("alice", Roles.Administrator);
        await CreateAsync("bob", Roles.Administrator);
        var alice = (await _repository.FindByUserNameAsync("alice", CancellationToken.None))!;

        var result = await _service.DeleteAsync(alice.Id, "Alice", CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
    }

    [Test]
    public async Task On_ne_peut_pas_supprimer_le_dernier_administrateur()
    {
        await CreateAsync("alice", Roles.Administrator);
        await CreateAsync("bob", Roles.Operator);
        var alice = (await _repository.FindByUserNameAsync("alice", CancellationToken.None))!;

        var result = await _service.DeleteAsync(alice.Id, "bob", CancellationToken.None);

        Assert.That(result.IsSuccess, Is.False);
    }

    [Test]
    public async Task Un_administrateur_peut_supprimer_un_autre_compte()
    {
        await CreateAsync("alice", Roles.Administrator);
        await CreateAsync("bob", Roles.Viewer);
        var bob = (await _repository.FindByUserNameAsync("bob", CancellationToken.None))!;

        var result = await _service.DeleteAsync(bob.Id, "alice", CancellationToken.None);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(await _repository.FindByUserNameAsync("bob", CancellationToken.None), Is.Null);
    }

    private sealed class InMemoryUserAccountRepository : IUserAccountRepository
    {
        private readonly List<UserAccount> _accounts = [];

        public Task<UserAccount?> FindByUserNameAsync(string userName, CancellationToken cancellationToken) =>
            Task.FromResult(_accounts.SingleOrDefault(account => account.UserName == userName));

        public Task<IReadOnlyList<UserAccount>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<UserAccount>>(_accounts.ToList());

        public Task AddAsync(UserAccount account, CancellationToken cancellationToken)
        {
            _accounts.Add(account with { Id = _accounts.Count + 1 });
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(long id, CancellationToken cancellationToken) =>
            Task.FromResult(_accounts.RemoveAll(account => account.Id == id) > 0);
    }
}
