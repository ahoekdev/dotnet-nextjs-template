# API recipes: just api [run|install|build|test|lint|fix]
mod api

# Web recipes: just web [run|install|build|lint|fix]
mod web

# List recipes
default:
    @just --list --list-submodules
