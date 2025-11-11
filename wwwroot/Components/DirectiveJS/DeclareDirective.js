angular.module('Invoicing').directive('declaretype', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/DeclareModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openDeclareModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentDeclare = model ? angular.copy(model) : {};
                $('#DeclareDetailsModal').modal('show');
            };

            // Save
            $scope.DeclareSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateDeclare/' + $scope.currentDeclare.id
                    : '/Master/CreateDeclare';

                $http.post(url, $scope.currentDeclare).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Declare Added');
                        $scope.onSuccess();
                        $('#DeclareDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add declare');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openDeclareModal(data);
                };
            }
        }
    };
});
