# API recipes: just api [run|install|build|test|lint|fix|migrate|migration NAME]
mod api

# Web recipes: just web [run|install|build|lint|fix]
mod web

# Database recipes: just db [up|down|reset]
mod db

# List recipes
default:
    @just --list --list-submodules
