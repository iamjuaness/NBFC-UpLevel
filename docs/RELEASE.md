# Flujo de ramas y releases

## Ramas
- `master`: solo código lanzado. Protegida. Recibe PRs desde `develop` (o `hotfix/*`).
- `develop`: rama por defecto e integración. Protegida. Recibe PRs de `feat/*`, `fix/*`, `chore/*`, `docs/*`, `release/*`.
- Nunca se hace commit directo ni force push a `develop` ni `master`.

## Ciclo diario
1. `git checkout develop; git pull; git checkout -b feat/<tema>`
2. Commits pequeños con Conventional Commits (`feat:`, `fix:`, `chore:`, `docs:`...).
3. `git push -u origin <rama>` y `gh pr create --base develop`.
4. Esperar el check `build` y mergear: `gh pr merge <n> --merge --delete-branch`.

## Publicar una versión
1. En el último PR de la etapa: `.github/scripts/bump.ps1 -Version X.Y.Z[-beta.N]` y commit `chore(release): vX.Y.Z`.
2. Mergear a `develop`. Para stable, PR `develop` -> `master` y mergear.
3. Crear el tag **después** del merge, sobre la rama destino:
   `git checkout <rama>; git pull; git tag vX.Y.Z; git push origin vX.Y.Z`
4. El workflow `Release` publica `setup.exe`, `.msi` y el zip. Un tag con `-` (`v1.9.0-beta.1`) se marca como prerelease.
5. Verificar: `gh release view vX.Y.Z --json assets`.

## Si la release falla
Arreglar con un PR a `develop`, y rehacer el tag sobre el nuevo commit
(`gh release delete <tag> --cleanup-tag --yes`, luego tag y push de nuevo).
Pedir confirmación antes de borrar un tag o release que alguien pudo descargar.
