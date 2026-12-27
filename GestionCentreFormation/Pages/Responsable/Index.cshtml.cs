
@page
@model GestionCentreFormation.Pages.Responsable.IndexModel

@{
    ViewData["Title"] = "Espace Responsable";
}

<div class="container mt-5">
    <h1>Bienvenue dans votre espace Responsable</h1>

    <p class="text-muted">
        Gérez les formations, les sessions et les demandes d'inscription.
    </p>

    <div class="row mt-4">

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Gestion des formations</h5>
                    <p>Ajouter et modifier les formations.</p>

                    <a asp-page="/Formations/Index"
                       class="btn btn-primary">
                        Consulter les formations
                    </a>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Gestion des sessions</h5>
                    <p>Créer et gérer les sessions de formation.</p>

                    <a asp-page="/Sessions/Index"
                       class="btn btn-primary">
                        Gérer les sessions
                    </a>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Demandes d'inscription</h5>
                    <p>Accepter ou refuser les demandes.</p>

                    <a asp-page="/Responsable/Inscriptions/Index"
                       class="btn btn-success">
                        Gérer les demandes
                    </a>
                </div>
            </div>
        </div>

    </div>
</div>

@page
@model GestionCentreFormation.Pages.Responsable.IndexModel

@{
    ViewData["Title"] = "Espace Responsable";
}

<div class="container mt-5">
    <h1>Bienvenue dans votre espace Responsable</h1>

    <p class="text-muted">
        Gérez les formations, les sessions et les demandes d'inscription.
    </p>

    <div class="row mt-4">

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Gestion des formations</h5>
                    <p>Ajouter et modifier les formations.</p>

                    <a asp-page="/Formations/Index"
                       class="btn btn-primary">
                        Consulter les formations
                    </a>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Gestion des sessions</h5>
                    <p>Créer et gérer les sessions de formation.</p>

                    <a asp-page="/Sessions/Index"
                       class="btn btn-primary">
                        Gérer les sessions
                    </a>
                </div>
            </div>
        </div>

        <div class="col-md-4 mb-3">
            <div class="card shadow-sm h-100">
                <div class="card-body">
                    <h5>Demandes d'inscription</h5>
                    <p>Accepter ou refuser les demandes.</p>

                    <a asp-page="/Responsable/Inscriptions/Index"
                       class="btn btn-success">
                        Gérer les demandes
                    </a>
                </div>
            </div>
        </div>

    </div>
</div>
