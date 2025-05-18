#pragma once
#include <functional>
#include <stack>
#include "search_tree.hpp"


template<
    typename tkey,
    typename tvalue>
class b_tree final:
    public search_tree<tkey, tvalue>
{

public:

    class node final
    {
        // TODO: здесь могла бы быть Ваша реклама =)
    };

    class iterator final
    {

    private:

        std::stack<node *> _path;

    public:

        explicit iterator(
            std::stack<node *> const &path):
                _path(path)
        {
            // TODO: ?!
        }

        iterator &operator++()
        {
            // TODO: impl

            return *this;
        }

        iterator operator++(
            int)
        {
            auto this_copy = *this;
            ++*this;
            return this_copy;
        }

        bool operator==(
            iterator const &other) const
        {
            return !(*this != other);
        }

        bool operator!=(
            iterator const &other) const
        {
            return !(*this == other);
        }

        std::tuple<tkey, tvalue &, size_t, size_t> operator*()
        {
            // TODO: unmock
            return std::make_tuple(tkey(), tvalue(), 0, 0);
        }

    };

    class iterator_const final
    {

    private:

        iterator _inner;

    public:

        explicit iterator_const(
            std::stack<node *> const &path):
                _inner(path)
        {
            // TODO: ?!
        }

        iterator_const &operator++()
        {
            ++_inner;

            return *this;
        }

        iterator_const operator++(
            int)
        {
            auto this_copy = *this;
            ++*this;
            return this_copy;
        }

        bool operator==(
            iterator_const const &other) const
        {
            return !(*this != other);
        }

        bool operator!=(
            iterator_const const &other) const
        {
            return !(*this == other);
        }

        std::tuple<tkey, tvalue const &, size_t, size_t> operator*()
        {
            // TODO: unmock
            return std::make_tuple(tkey(), tvalue(), 0, 0);
        }

    };

private:

    size_t _elements_count;

public:

    b_tree(
        size_t t,
        std::function<int(tkey const &, tkey const &)> comparer):
            _elements_count(0)
    {
        throw std::exception(); // "not_implemented"
    }

public:

    void insert(
        tkey const &key,
        tvalue const &value) override
    {
        throw std::exception();

        ++_elements_count;
    }

    void insert(
        tkey const &key,
        tvalue &&value) override
    {
        throw std::exception();

        ++_elements_count;
    }

    void update(
        tkey const &key,
        tvalue const &value) override
    {
        throw std::exception();
    }

    void update(
        tkey const &key,
        tvalue &&value) override
    {
        throw std::exception();
    }

    tvalue &obtain(
        tkey const &key) override
    {
        throw std::exception();
    }

    tvalue dispose(
        tkey const &key) override
    {
        throw std::exception();

        --_elements_count;
    }

    std::vector<typename associative_container<tkey, tvalue>::key_value_pair> obtain_between(
        tkey const &lower_bound,
        tkey const &upper_bound,
        bool lower_bound_inclusive,
        bool upper_bound_inclusive) override
    {
        throw std::exception();
    }

public:

    [[nodiscard]] size_t elements_count() const override
    {
        return _elements_count;
    }

public:

    iterator begin() const
    {
        std::stack<node *> path;
        // TODO: initialize stack

        return iterator(path);
    }

    iterator end() const
    {
        return iterator(std::stack<node *>());
    }

    iterator_const cbegin() const
    {
        std::stack<node *> path;
        // TODO: initialize stack

        return iterator_const(path);
    }

    iterator_const cend() const
    {
        return iterator_const(std::stack<node *>());
    }

};