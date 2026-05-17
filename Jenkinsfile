pipeline {
    agent any

    environment {
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
        PROJECT = 'src/AiInfraLab/AiInfraLab.csproj'
    }

    stages {
        stage('Restore') {
            steps {
                sh 'dotnet restore $PROJECT'
            }
        }

        stage('Build') {
            steps {
                sh 'dotnet build $PROJECT --configuration Release --no-restore'
            }
        }

        stage('Publish') {
            steps {
                sh 'dotnet publish $PROJECT --configuration Release --output ./artifacts/app'
            }
        }

        stage('Docker Compose Smoke Check') {
            steps {
                sh 'docker compose config'
            }
        }
    }
}
